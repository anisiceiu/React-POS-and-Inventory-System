using Microsoft.EntityFrameworkCore;
using Northwind.Application.DTOs;
using Northwind.Core.Entities;
using Northwind.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Infrastructure.Repositories
{
    public class FinancialAccountingRepository : IFinancialAccountingRepository
    {
        protected readonly POSContext _context;

        public FinancialAccountingRepository(POSContext context)
        {
            _context = context;
        }

        public async Task<Payment> AddPaymentAsync(Payment payment)
        {
            if (payment == null)
                throw new ArgumentNullException(nameof(payment));

            try
            {
                // 1️⃣ Validate Transaction Type and Required IDs
                switch (payment.TransactionType)
                {
                    case "Sale":
                    case "SaleReturn":
                        if (payment.CustomerId == null) throw new Exception("Customer is required.");
                        break;
                    case "Purchase":
                    case "PurchaseReturn":
                        if (payment.SupplierId == null) throw new Exception("Supplier is required.");
                        break;
                    case "Expense":
                    case "Salary":
                    case "Investment":
                    case "CashTransfer":
                    case "BankToCashTransfer":
                    case "Adjustment":
                        // Manual payments
                        break;
                    default:
                        throw new Exception("Invalid TransactionType.");
                }

                // 2️⃣ Set Payment Date
                if (!payment.PaymentDate.HasValue)
                    payment.PaymentDate = DateTime.Now;

                // 3️⃣ Validate Account
                var account = await _context.Accounts
                    .FirstOrDefaultAsync(a => a.AccountId == payment.AccountId && a.IsActive);
                if (account == null) throw new Exception("Invalid Account.");

                // 4️⃣ Insert Payment
                payment.PaymentType = payment.PaymentMethod;
                payment.ReferenceType = payment.TransactionType;
                _context.Payments.Add(payment);
                await _context.SaveChangesAsync();

                // 5️⃣ Process linked payments (Sale/Purchase)
                if (payment.Amount > 0)
                {
                    if (payment.TransactionId > 0)
                    {
                        switch (payment.TransactionType)
                        {
                            case "Sale":
                            case "SaleReturn":
                                await UpdateCustomerBalanceAsync(payment.TransactionId, payment.TransactionType);
                                break;
                            case "Purchase":
                            case "PurchaseReturn":
                                await UpdateSupplierBalanceAsync(payment.TransactionId, payment.TransactionType);
                                break;
                        }
                    }
                    else
                    {
                        // 6️⃣ Manual / Common Payments
                        var fiscalYear = await _context.FiscalYears
                            .FirstOrDefaultAsync(f => f.IsCurrent);

                        var journalEntry = new JournalEntry
                        {
                            FiscalYearId = fiscalYear.FiscalYearId,
                            EntryDate = payment.PaymentDate.Value,
                            Description = payment.TransactionType switch
                            {
                                "Expense" => "Expense Payment",
                                "Salary" => "Salary Payment",
                                "Investment" => "Investment Payment",
                                "CashTransfer" => "Cash Transfer",
                                "BankToCashTransfer" => "Bank to Cash Transfer",
                                "Adjustment" => "Adjustment Payment",
                                _ when payment.CustomerId.HasValue => $"Customer Payment {payment.CustomerId}",
                                _ when payment.SupplierId.HasValue => $"Supplier Payment {payment.SupplierId}",
                                _ => "Manual Payment"
                            },
                            ReferenceType = payment.TransactionType,
                            ReferenceId = 0
                        };
                        _context.JournalEntries.Add(journalEntry);
                        await _context.SaveChangesAsync();

                        var lines = new List<JournalEntryLine>();

                        if (payment.CustomerId.HasValue)
                        {
                            // Debit Cash/Bank
                            lines.Add(new JournalEntryLine
                            {
                                JournalEntryId = journalEntry.JournalEntryId,
                                AccountId = account.AccountId,
                                Debit = payment.Amount,
                                Credit = 0,
                                Description = $"Cash/Bank received from Customer {payment.CustomerId}"
                            });

                            // Credit Accounts Receivable
                            var arAccount = await _context.Accounts.FirstAsync(a => a.AccountCode == "1202");
                            lines.Add(new JournalEntryLine
                            {
                                JournalEntryId = journalEntry.JournalEntryId,
                                AccountId = arAccount.AccountId,
                                Debit = 0,
                                Credit = payment.Amount,
                                Description = $"Reduce Customer {payment.CustomerId} Balance"
                            });

                            await UpdateCustomerBalance(payment.CustomerId.Value);
                        }
                        else if (payment.SupplierId.HasValue)
                        {
                            // Debit Accounts Payable
                            var apAccount = await _context.Accounts.FirstAsync(a => a.AccountCode == "2001");
                            lines.Add(new JournalEntryLine
                            {
                                JournalEntryId = journalEntry.JournalEntryId,
                                AccountId = apAccount.AccountId,
                                Debit = payment.Amount,
                                Credit = 0,
                                Description = $"Reduce Supplier {payment.SupplierId} Balance"
                            });

                            // Credit Cash/Bank
                            lines.Add(new JournalEntryLine
                            {
                                JournalEntryId = journalEntry.JournalEntryId,
                                AccountId = account.AccountId,
                                Debit = 0,
                                Credit = payment.Amount,
                                Description = $"Cash/Bank Payment to Supplier {payment.SupplierId}"
                            });

                            await UpdateSupplierBalance(payment.SupplierId.Value);
                        }
                        else
                        {
                            // Expense / Manual Payment
                            lines.Add(new JournalEntryLine
                            {
                                JournalEntryId = journalEntry.JournalEntryId,
                                AccountId = account.AccountId,
                                Debit = 0,
                                Credit = payment.Amount,
                                Description = "Manual Payment Credit"
                            });

                            var expenseAccount = await _context.Accounts.FirstAsync(a => a.AccountCode == "5201"); // default expense
                            lines.Add(new JournalEntryLine
                            {
                                JournalEntryId = journalEntry.JournalEntryId,
                                AccountId = expenseAccount.AccountId,
                                Debit = payment.Amount,
                                Credit = 0,
                                Description = "Manual Payment Debit"
                            });
                        }

                        _context.JournalEntryLines.AddRange(lines);
                        await _context.SaveChangesAsync();

                        // Update Account Balances
                        foreach (var line in lines)
                        {
                            var balance = await _context.AccountBalances
                                .FirstOrDefaultAsync(b => b.AccountId == line.AccountId && b.FiscalYearId == fiscalYear.FiscalYearId);

                            if (balance == null)
                            {
                                balance = new AccountBalance
                                {
                                    AccountId = line.AccountId,
                                    FiscalYearId = fiscalYear.FiscalYearId,
                                    DebitTotal = 0,
                                    CreditTotal = 0,
                                    ClosingBalance = 0
                                };
                                _context.AccountBalances.Add(balance);
                                await _context.SaveChangesAsync();
                            }

                            balance.DebitTotal += line.Debit ?? 0;
                            balance.CreditTotal += line.Credit ?? 0;
                            balance.ClosingBalance += (line.Debit ?? 0) - (line.Credit ?? 0);

                            _context.AccountBalances.Update(balance);
                        }
                        await _context.SaveChangesAsync();
                    }
                }

                return payment;
            }
            catch
            {
                throw;
            }
        }

        // -----------------------
        // Update Customer Balance
        // -----------------------
        private async Task UpdateCustomerBalanceAsync(int saleId, string transactionType)
        {
            var sale = await _context.Sales.FindAsync(saleId);
            if (sale == null) return;

            var totalPaid = await _context.Payments
                .Where(p => p.TransactionType == "Sale" && p.TransactionId == sale.SaleId)
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            sale.Status = totalPaid >= sale.TotalAmount ? "Paid" : "Partially Paid";

            if (sale.CustomerId.HasValue)
            {
                var customer = await _context.Customers.FindAsync(sale.CustomerId.Value);
                if (customer != null)
                {
                    customer.BalanceDue = await _context.Sales
                        .Where(s => s.CustomerId == customer.CustomerId)
                        .SumAsync(s => s.TotalAmount)
                        - await _context.Payments
                            .Where(p => p.CustomerId == customer.CustomerId &&
                                        (p.TransactionType == "Sale" || p.TransactionType == "SaleReturn"))
                            .SumAsync(p => (decimal?)p.Amount ?? 0);
                }
            }
        }

        // -----------------------
        // Update Supplier Balance
        // -----------------------
        private async Task UpdateSupplierBalanceAsync(int purchaseId, string transactionType)
        {
            var purchase = await _context.Purchases.FindAsync(purchaseId);
            if (purchase == null) return;

            var totalPaid = await _context.Payments
                .Where(p => p.TransactionType == "Purchase" && p.TransactionId == purchase.PurchaseId)
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            purchase.Status = totalPaid >= purchase.TotalAmount ? "Paid" : "Partially Paid";

            if (purchase.SupplierId.HasValue)
            {
                var supplier = await _context.Suppliers.FindAsync(purchase.SupplierId.Value);
                if (supplier != null)
                {
                    supplier.BalanceDue = await _context.Purchases
                        .Where(s => s.SupplierId == supplier.SupplierId)
                        .SumAsync(s => s.TotalAmount)
                        - await _context.Payments
                            .Where(p => p.SupplierId == supplier.SupplierId &&
                                        (p.TransactionType == "Purchase" || p.TransactionType == "PurchaseReturn"))
                            .SumAsync(p => (decimal?)p.Amount ?? 0);
                }
            }
        }

        // -----------------------
        // Create JournalEntry for Manual Payments
        // -----------------------
        private async Task CreateJournalEntryForManualPaymentAsync(Payment payment)
        {
            if (payment.Amount <= 0) return;

            // Create JournalEntry header
            var journalEntry = new JournalEntry
            {
                EntryDate = payment.PaymentDate.Value,
                Description = payment.Notes ?? payment.TransactionType,
                ReferenceType = payment.TransactionType,
                ReferenceId = payment.PaymentId,
                FiscalYearId = (await GetCurrentFiscalYearAsync()).FiscalYearId, // set dynamically as needed
                JournalEntryLines = new List<JournalEntryLine>()
            };

            // Determine Debit/Credit accounts
            int debitAccountId = 0, creditAccountId = 0;

            switch (payment.TransactionType)
            {
                case "Expense":
                    debitAccountId = payment.ReferenceId > 0 ? payment.ReferenceId : 5201; // Office Expense
                    creditAccountId = payment.AccountId;
                    break;
                case "Salary":
                    debitAccountId = 5301; // Salary Expense
                    creditAccountId = payment.AccountId;
                    break;
                case "Investment":
                    debitAccountId = 5401; // Investment Expense
                    creditAccountId = payment.AccountId;
                    break;
                case "CashTransfer":
                case "BankToCashTransfer":
                    debitAccountId = payment.AccountId; // Destination
                    creditAccountId = payment.ReferenceId > 0 ? payment.ReferenceId : 101; // Source
                    break;
                case "Adjustment":
                    debitAccountId = 6001; // Adjustment Account
                    creditAccountId = payment.AccountId;
                    break;
            }

            // Add JournalEntryLines
            journalEntry.JournalEntryLines.Add(new JournalEntryLine
            {
                AccountId = debitAccountId,
                Debit = payment.Amount,
                Credit = 0,
                Description = payment.Notes
            });

            journalEntry.JournalEntryLines.Add(new JournalEntryLine
            {
                AccountId = creditAccountId,
                Debit = 0,
                Credit = payment.Amount,
                Description = payment.Notes
            });

            _context.JournalEntries.Add(journalEntry);
            await _context.SaveChangesAsync();
        }

        public async Task<FiscalYear?> GetCurrentFiscalYearAsync()
        {
            var today = DateTime.Today;
            return await _context.FiscalYears
                .FirstOrDefaultAsync(fy => fy.StartDate <= today && fy.EndDate >= today);
        }

        public async Task<Account?> GetByCodeAsync(string accountCode)
        {
            return await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountCode == accountCode);
        }

        public async Task<AccountBalance?> GetByAccountAndFiscalYearAsync(int accountId, int fiscalYearId)
        {
            return await _context.AccountBalances
                .FirstOrDefaultAsync(ab => ab.AccountId == accountId && ab.FiscalYearId == fiscalYearId);
        }

        public async Task<List<Account>> GetAllCashOrBankAccountsAsync()
        {
            var accounts = await _context.Accounts
                            .Where(a => a.IsActive && (a.AccountName.Equals("Cash") || a.AccountName.Equals("Bank")))
                            .Select(a => new Account { AccountId = a.AccountId, AccountName = a.AccountName })
                            .ToListAsync();

            return accounts;
        }

        public async Task<List<Account>> GetAllPaymentAccountsAsync()
        {
            var paymentAccounts = await _context.Accounts
                      .Where(a => a.IsActive
                                  && (a.AccountType == "Asset" || a.AccountType.Contains("Adjustment")))
                      .ToListAsync();

            return paymentAccounts;
        }

        public async Task UpdateCustomerBalance(int customerId)
        {
            var totalInvoices = await _context.Sales
                .Where(s => s.CustomerId == customerId)
                .SumAsync(s => s.TotalAmount);

            var totalPayments = await _context.Payments
                .Where(p => p.CustomerId == customerId &&
                            (p.TransactionType == "Sale" || p.TransactionType == "SaleReturn"))
                .SumAsync(p => (decimal?)p.Amount ?? 0);

            var customer = await _context.Customers.FindAsync(customerId);
            if (customer != null)
                customer.BalanceDue = totalInvoices - totalPayments;
        }

        public async Task UpdateSupplierBalance(int supplierId)
        {
            var totalPurchases = await _context.Purchases
                .Where(s => s.SupplierId == supplierId)
                .SumAsync(s => s.TotalAmount);

            var totalPayments = await _context.Payments
                .Where(p => p.SupplierId == supplierId &&
                            (p.TransactionType == "Purchase" || p.TransactionType == "PurchaseReturn"))
                .SumAsync(p => (decimal?)p.Amount ?? 0);

            var supplier = await _context.Suppliers.FindAsync(supplierId);
            if (supplier != null)
                supplier.BalanceDue = totalPurchases - totalPayments;
        }

        public async Task<BalanceSheetResult> GetBalanceSheetAsync(DateTime asOfDate)
        {
            var result = new BalanceSheetResult();

            var conn = _context.Database.GetDbConnection();
            await conn.OpenAsync();

            using var command = conn.CreateCommand();
            command.CommandText = "GetBalanceSheet";
            command.CommandType = CommandType.StoredProcedure;

            var param = command.CreateParameter();
            param.ParameterName = "@AsOfDate";
            param.Value = asOfDate;
            command.Parameters.Add(param);

            using var reader = await command.ExecuteReaderAsync();

            // 1️⃣ Assets
            while (await reader.ReadAsync())
            {
                result.Assets.Add(new BalanceSheet
                {
                    Category = reader.GetString(reader.GetOrdinal("Category")),
                    AccountCode = reader.GetString(reader.GetOrdinal("AccountCode")),
                    AccountName = reader.GetString(reader.GetOrdinal("AccountName")),
                    Balance = reader.IsDBNull(reader.GetOrdinal("Balance")) ? null : reader.GetDecimal(reader.GetOrdinal("Balance"))
                });
            }

            // 2️⃣ Liabilities
            await reader.NextResultAsync();
            while (await reader.ReadAsync())
            {
                result.Liabilities.Add(new BalanceSheet
                {
                    Category = reader.GetString(reader.GetOrdinal("Category")),
                    AccountCode = reader.GetString(reader.GetOrdinal("AccountCode")),
                    AccountName = reader.GetString(reader.GetOrdinal("AccountName")),
                    Balance = reader.IsDBNull(reader.GetOrdinal("Balance")) ? null : reader.GetDecimal(reader.GetOrdinal("Balance"))
                });
            }

            // 3️⃣ Equity
            await reader.NextResultAsync();
            while (await reader.ReadAsync())
            {
                result.Equity.Add(new BalanceSheet
                {
                    Category = reader.GetString(reader.GetOrdinal("Category")),
                    AccountCode = reader.GetString(reader.GetOrdinal("AccountCode")),
                    AccountName = reader.GetString(reader.GetOrdinal("AccountName")),
                    Balance = reader.IsDBNull(reader.GetOrdinal("Balance")) ? null : reader.GetDecimal(reader.GetOrdinal("Balance"))
                });
            }

            return result;
        }

        public async Task<CashFlowReport> GetCashFlowAsync(DateTime startDate, DateTime endDate)
        {
            var report = new CashFlowReport();

            var conn = _context.Database.GetDbConnection();
            await conn.OpenAsync();

            using var command = conn.CreateCommand();
            command.CommandText = "GetCashFlow";
            command.CommandType = CommandType.StoredProcedure;

            var paramStart = command.CreateParameter();
            paramStart.ParameterName = "@StartDate";
            paramStart.Value = startDate;
            command.Parameters.Add(paramStart);

            var paramEnd = command.CreateParameter();
            paramEnd.ParameterName = "@EndDate";
            paramEnd.Value = endDate;
            command.Parameters.Add(paramEnd);

            using var reader = await command.ExecuteReaderAsync();

            // 1️⃣ Cash Inflows
            while (await reader.ReadAsync())
            {
                report.Inflows.Add(new CashFlowDto
                {
                    FlowType = reader.GetString(reader.GetOrdinal("FlowType")),
                    AccountCode = reader.GetString(reader.GetOrdinal("AccountCode")),
                    AccountName = reader.GetString(reader.GetOrdinal("AccountName")),
                    Amount = reader.IsDBNull(reader.GetOrdinal("Amount"))
                        ? 0m
                        : reader.GetDecimal(reader.GetOrdinal("Amount"))
                });
            }

            // 2️⃣ Cash Outflows
            await reader.NextResultAsync();
            while (await reader.ReadAsync())
            {
                report.Outflows.Add(new CashFlowDto
                {
                    FlowType = reader.GetString(reader.GetOrdinal("FlowType")),
                    AccountCode = reader.GetString(reader.GetOrdinal("AccountCode")),
                    AccountName = reader.GetString(reader.GetOrdinal("AccountName")),
                    Amount = reader.IsDBNull(reader.GetOrdinal("Amount"))
                        ? 0m
                        : reader.GetDecimal(reader.GetOrdinal("Amount"))
                });
            }

            // 3️⃣ Net Cash Flow
            await reader.NextResultAsync();
            if (await reader.ReadAsync())
            {
                report.NetCashFlow = reader.IsDBNull(0)
                    ? 0m
                    : reader.GetDecimal(0);
            }

            return report;
        }

        public async Task<ProfitLossReport> GetProfitLossAsync(DateTime startDate, DateTime endDate)
        {
            var report = new ProfitLossReport();

            var conn = _context.Database.GetDbConnection();
            await conn.OpenAsync();

            using var command = conn.CreateCommand();
            command.CommandText = "GetProfitLoss";
            command.CommandType = CommandType.StoredProcedure;

            var paramStart = command.CreateParameter();
            paramStart.ParameterName = "@StartDate";
            paramStart.Value = startDate;
            command.Parameters.Add(paramStart);

            var paramEnd = command.CreateParameter();
            paramEnd.ParameterName = "@EndDate";
            paramEnd.Value = endDate;
            command.Parameters.Add(paramEnd);

            using var reader = await command.ExecuteReaderAsync();

            // 1️⃣ Revenues
            while (await reader.ReadAsync())
            {
                report.Revenues.Add(new ProfitLossDto
                {
                    Category = reader.GetString(reader.GetOrdinal("Category")),
                    AccountCode = reader.GetString(reader.GetOrdinal("AccountCode")),
                    AccountName = reader.GetString(reader.GetOrdinal("AccountName")),
                    Amount = reader.IsDBNull(reader.GetOrdinal("Amount"))
                        ? 0m
                        : reader.GetDecimal(reader.GetOrdinal("Amount"))
                });
            }

            // 2️⃣ Expenses
            await reader.NextResultAsync();
            while (await reader.ReadAsync())
            {
                report.Expenses.Add(new ProfitLossDto
                {
                    Category = reader.GetString(reader.GetOrdinal("Category")),
                    AccountCode = reader.GetString(reader.GetOrdinal("AccountCode")),
                    AccountName = reader.GetString(reader.GetOrdinal("AccountName")),
                    Amount = reader.IsDBNull(reader.GetOrdinal("Amount"))
                        ? 0m
                        : reader.GetDecimal(reader.GetOrdinal("Amount"))
                });
            }

            // 3️⃣ Net Profit
            await reader.NextResultAsync();
            if (await reader.ReadAsync())
            {
                report.NetProfit = reader.IsDBNull(0)
                    ? 0m
                    : reader.GetDecimal(0);
            }

            return report;
        }

        public async Task<TrialBalanceReport> GetTrialBalanceAsync(DateTime startDate, DateTime endDate)
        {
            var report = new TrialBalanceReport();

            var conn = _context.Database.GetDbConnection();
            await conn.OpenAsync();

            using var command = conn.CreateCommand();
            command.CommandText = "GetTrialBalance";
            command.CommandType = CommandType.StoredProcedure;

            var paramStart = command.CreateParameter();
            paramStart.ParameterName = "@StartDate";
            paramStart.Value = startDate;
            command.Parameters.Add(paramStart);

            var paramEnd = command.CreateParameter();
            paramEnd.ParameterName = "@EndDate";
            paramEnd.Value = endDate;
            command.Parameters.Add(paramEnd);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                report.Accounts.Add(new TrialBalanceDto
                {
                    AccountCode = reader.GetString(reader.GetOrdinal("AccountCode")),
                    AccountName = reader.GetString(reader.GetOrdinal("AccountName")),
                    AccountType = reader.GetString(reader.GetOrdinal("AccountType")),
                    TotalDebit = reader.IsDBNull(reader.GetOrdinal("TotalDebit"))
                        ? 0m
                        : reader.GetDecimal(reader.GetOrdinal("TotalDebit")),
                    TotalCredit = reader.IsDBNull(reader.GetOrdinal("TotalCredit"))
                        ? 0m
                        : reader.GetDecimal(reader.GetOrdinal("TotalCredit")),
                    NetBalance = reader.IsDBNull(reader.GetOrdinal("NetBalance"))
                        ? 0m
                        : reader.GetDecimal(reader.GetOrdinal("NetBalance"))
                });
            }

            return report;
        }

        public async Task<SalesSummaryDto> GetSalesSummary()
        {
            var result = _context.Database.SqlQuery<SalesSummaryDto>($"EXEC sp_GetSalesSummary").ToList();

            return result.FirstOrDefault() ?? new SalesSummaryDto();
        }

        public async Task<List<MonthlyRevenueDto>> GetMonthlyRevenue(int year)
        {
            var result = _context.Database.SqlQuery<MonthlyRevenueDto>($"EXEC GetMonthlyRevenue @Year={year}").ToList();
            return result;
        }

        public async Task<List<SalesByCategoryDto>> GetSalesByCategoryAsync(DateTime? startDate, DateTime? endDate)
        {
            var result = _context.Database.SqlQuery<SalesByCategoryDto>($"EXEC GetSalesByCategory @StartDate={startDate},@EndDate={endDate}").ToList();
            return result;
        }

        public async Task<List<PaymentModel>> GetPaymentsAsync(DateTime? startDate, DateTime? endDate, string paymentType)
        {
            var result = _context.Database.SqlQuery<PaymentModel>($"EXEC GetPayments {startDate}, {endDate}, {paymentType}").ToList();
            return result;
        }

        public async Task<List<StockInOutModel>> GetStockInOutReport(DateTime startDate, DateTime endDate)
        {
            var result = _context.Database.SqlQuery<StockInOutModel>($"EXEC GetStockInOutReport @StartDate = {startDate}, @EndDate = {endDate}").ToList();

            return result;
        }

        public async Task AddOpeningBalanceAsync(
                decimal? cashAmount,
                decimal? bankAmount,
                List<StockOpeningBalanceDto> stockItems)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                int fiscalYearId = (await GetCurrentFiscalYearAsync())?.FiscalYearId
                    ?? throw new InvalidOperationException("No current fiscal year defined.");

                // ✅ Prevent multiple opening balance entries
                bool exists = await _context.JournalEntries
                    .AnyAsync(j => j.FiscalYearId == fiscalYearId && j.ReferenceType == "OpeningBalance");

                if (exists)
                    throw new InvalidOperationException($"Opening balance already exists for fiscal year {fiscalYearId}.");

                // ✅ Create Journal Entry
                var journalEntry = new JournalEntry
                {
                    FiscalYearId = fiscalYearId,
                    EntryDate = DateTime.UtcNow,
                    Description = "Opening Balance Entry",
                    ReferenceType = "OpeningBalance",
                    ReferenceId = fiscalYearId, // can be fiscal year ID
                    JournalEntryLines = new List<JournalEntryLine>()
                };

                // 🔹 Cash
                if (cashAmount.HasValue && cashAmount.Value > 0)
                {
                    journalEntry.JournalEntryLines.Add(new JournalEntryLine
                    {
                        AccountId = 101, // Cash
                        Debit = cashAmount.Value,
                        Credit = 0,
                        Description = "Opening Cash Balance"
                    });

                    journalEntry.JournalEntryLines.Add(new JournalEntryLine
                    {
                        AccountId = 6001, // Adjustment Account
                        Debit = 0,
                        Credit = cashAmount.Value,
                        Description = "Offset for Cash Opening Balance"
                    });
                }

                // 🔹 Bank
                if (bankAmount.HasValue && bankAmount.Value > 0)
                {
                    journalEntry.JournalEntryLines.Add(new JournalEntryLine
                    {
                        AccountId = 102, // Bank
                        Debit = bankAmount.Value,
                        Credit = 0,
                        Description = "Opening Bank Balance"
                    });

                    journalEntry.JournalEntryLines.Add(new JournalEntryLine
                    {
                        AccountId = 6001, // Adjustment Account
                        Debit = 0,
                        Credit = bankAmount.Value,
                        Description = "Offset for Bank Opening Balance"
                    });
                }

                // 🔹 Stock
                if (stockItems != null && stockItems.Any())
                {
                    foreach (var item in stockItems)
                    {
                        decimal totalValue = item.Quantity * item.UnitCost;

                        // Inventory Debit
                        journalEntry.JournalEntryLines.Add(new JournalEntryLine
                        {
                            AccountId = 1201, // Inventory
                            Debit = totalValue,
                            Credit = 0,
                            Description = $"Opening Stock Balance (Product {item.ProductId})"
                        });

                        // Adjustment Credit
                        journalEntry.JournalEntryLines.Add(new JournalEntryLine
                        {
                            AccountId = 6001, // Adjustment Account
                            Debit = 0,
                            Credit = totalValue,
                            Description = $"Offset for Stock Opening Balance (Product {item.ProductId})"
                        });

                        // Inventory transaction record
                        _context.InventoryTransactions.Add(new InventoryTransaction
                        {
                            ProductId = item.ProductId,
                            TransactionType = "OpeningBalance",
                            Quantity = item.Quantity,
                            UnitCost = item.UnitCost,
                            TransactionDate = DateTime.UtcNow,
                            ReferenceId = fiscalYearId,
                            Notes = "Opening Stock Balance"
                        });
                    }
                }

                // ✅ Save everything
                _context.JournalEntries.Add(journalEntry);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

    }
}
