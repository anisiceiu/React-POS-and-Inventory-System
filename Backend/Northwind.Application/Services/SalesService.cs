using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Northwind.Application.Common;
using Northwind.Application.DTOs;
using Northwind.Application.Interfaces;
using Northwind.Core.Entities;
using Northwind.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.Services
{
    public class SalesService : ISalesService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SalesService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<SaleDto>> SearchSalesAsync(string customerName = null,string customerPhone = null, string invoiceNumber = null)
        {
            var sql = "EXEC [dbo].[SearchSales] @CustomerName={0}, @CustomerPhone={1}, @InvoiceNumber={2}";

            var results = await _unitOfWork.SqlQueryAsync<SaleDto>(sql, customerName, customerPhone, invoiceNumber);

            return results;
        }

        public async Task<IEnumerable<SaleDto>> GetAllAsync()
        {
            var sales = await _unitOfWork.SqlQueryAsync<SaleDto>("EXEC GetSalesWithDetails");
            return sales;
        }

        public async Task<SaleDto?> GetByIdAsync(int id)
        {
            var sale = await _unitOfWork.SaleRepository.GetByIdAsync(id);
            return sale == null ? null : _mapper.Map<SaleDto>(sale);
        }

        public async Task<SaleDto> CreateAsync(SaleDto saleDto)
        {
            var sale = _mapper.Map<Sale>(saleDto);
            await _unitOfWork.SaleRepository.AddAsync(sale);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<SaleDto>(sale);
        }

        public async Task<bool> UpdateAsync(SaleDto saleDto)
        {
            var sale = _mapper.Map<Sale>(saleDto);
            await _unitOfWork.SaleRepository.UpdateAsync(sale);
            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var sale = await _unitOfWork.SaleRepository.GetByIdAsync(id);
            if (sale == null) return false;
            await _unitOfWork.SaleRepository.DeleteAsync(sale);
            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0;
        }

        //public async Task ProcessSaleAsync(SaleDto saleDto, List<SaleDetailDto> detailsDto, PaymentDto paymentDto)
        //{
        //    await _unitOfWork.BeginTransactionAsync();
        //    try
        //    {
        //        var sale = _mapper.Map<Sale>(saleDto);
        //        var details = _mapper.Map<List<SaleDetail>>(detailsDto);
        //        var payment = _mapper.Map<Payment>(paymentDto);

        //        // 1. Insert sale
        //        sale.InvoiceNumber = await GenerateNewSaleInvoiceNumberAsync();
        //        await _unitOfWork.SaleRepository.AddAsync(sale);
        //        await _unitOfWork.SaveChangesAsync();

        //        // 2. Insert details
        //        foreach (var d in details)
        //        {
        //            d.SaleId = sale.SaleId;
        //            await _unitOfWork.SaleDetailRepository.AddAsync(d);

        //            // 3. Inventory OUT
        //            var inventory = new InventoryTransaction
        //            {
        //                ProductId = d.ProductId,
        //                TransactionType = "Sale",
        //                Quantity = -d.Quantity,
        //                UnitCost = d.UnitPrice,
        //                TransactionDate = DateTime.Now,
        //                ReferenceId = sale.SaleId,
        //                Notes = $"Sold to {sale.CustomerId}"
        //            };
        //            await _unitOfWork.InventoryTransactionRepository.AddAsync(inventory);

        //            //6.product
        //            var product = await _unitOfWork.ProductRepository.GetByIdAsync(Convert.ToInt32(d.ProductId));
        //            product.UnitsInStock -= (short)d.Quantity;
        //            await _unitOfWork.ProductRepository.UpdateAsync(product);
        //        }

        //        // 4. Payment
        //        payment.TransactionId = sale.SaleId;
        //        await _unitOfWork.PaymentRepository.AddAsync(payment);

        //        // 5. Accounts update cash accounting not used
        //        //var account = await _unitOfWork.FinancialAccountRepository
        //        //    .GetByIdAsync(Convert.ToInt32(paymentDto.AccountId)); // Cash,bank account
        //        //account.Balance += payment.Amount;
        //        //await _unitOfWork.FinancialAccountRepository.UpdateAsync(account);

        //        // Commit
        //        await _unitOfWork.CommitTransactionAsync();
        //    }
        //    catch
        //    {
        //        await _unitOfWork.RollbackTransactionAsync();
        //        throw;
        //    }
        //}

        public async Task<int> ProcessSaleAsync(
     SaleDto saleDto,
     List<SaleDetailDto> detailsDto,
     PaymentDto? paymentDto = null) // optional for credit sales
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var sale = _mapper.Map<Sale>(saleDto);
                var details = _mapper.Map<List<SaleDetail>>(detailsDto);

                // 1️⃣ Insert Sale Header
                sale.InvoiceNumber = await GenerateNewSaleInvoiceNumberAsync();
                await _unitOfWork.SaleRepository.AddAsync(sale);
                await _unitOfWork.SaveChangesAsync();

                decimal totalSaleNet = 0;
                decimal totalSaleTax = 0;
                decimal totalSaleGross = 0;
                decimal totalCOGS = 0;

                // 2️⃣ Insert Sale Details & Inventory Transactions
                foreach (var d in details)
                {
                    d.SaleId = sale.SaleId;

                    decimal lineNet = d.Quantity * d.UnitPrice;
                    decimal lineTax = lineNet * d.TaxRate/100;
                    decimal lineTotal = lineNet + lineTax;

                    d.TaxAmount = lineTax;
                    d.TotalPrice = lineTotal;

                    await _unitOfWork.SaleDetailRepository.AddAsync(d);

                    var product = await _unitOfWork.ProductRepository.GetByIdAsync(Convert.ToInt32(d.ProductId));

                    var inventory = new InventoryTransaction
                    {
                        ProductId = d.ProductId,
                        TransactionType = "Sale",
                        Quantity = -d.Quantity,
                        UnitCost = product.CostPrice ?? 0,
                        TransactionDate = DateTime.Now,
                        ReferenceId = sale.SaleId,
                        Notes = $"Sold to Customer {sale.CustomerId}"
                    };
                    await _unitOfWork.InventoryTransactionRepository.AddAsync(inventory);

                    product.UnitsInStock -= d.Quantity;
                    await _unitOfWork.ProductRepository.UpdateAsync(product);

                    totalSaleNet += lineNet;
                    totalSaleTax += lineTax;
                    totalSaleGross += lineTotal;
                    totalCOGS += d.Quantity * (product.CostPrice ?? 0);
                }

                totalSaleGross -= Convert.ToDecimal(sale.Discount);
                // 3️⃣ Process Payment (optional)
                decimal paidAmount = 0;
                if (paymentDto != null && paymentDto.Amount > 0)
                {
                    var payment = _mapper.Map<Payment>(paymentDto);
                    payment.TransactionId = sale.SaleId;
                    payment.TransactionType = "Sale";
                    payment.ReferenceType = "Sale";
                    payment.PaymentDate = DateTime.Now;

                    await _unitOfWork.FinancialAccountingRepository.AddPaymentAsync(payment);
                    paidAmount = payment.Amount;
                }
                else if (sale.CustomerId.HasValue) // credit purchase
                {
                    var customer = await _unitOfWork.CustomerRepository.GetByIdAsync(sale.CustomerId.Value);
                    customer.BalanceDue += totalSaleGross;
                    await _unitOfWork.CustomerRepository.UpdateAsync(customer);
                }

                // 3a️⃣ Update Sale Payment Info
                sale.PaidAmount = paidAmount;
                sale.BalanceAmount = totalSaleGross - paidAmount;

                sale.PaymentStatus = paidAmount == 0
                    ? PaymentStatus.Unpaid
                    : (paidAmount < totalSaleGross ? PaymentStatus.Partial : PaymentStatus.Paid);

                await _unitOfWork.SaleRepository.UpdateAsync(sale);

                // 4️⃣ Create Journal Entry
                var fiscalYear = await _unitOfWork.FinancialAccountingRepository.GetCurrentFiscalYearAsync();
                var journalEntry = new JournalEntry
                {
                    FiscalYearId = fiscalYear.FiscalYearId,
                    EntryDate = DateTime.Now,
                    Description = $"Sale Invoice {sale.InvoiceNumber}",
                    ReferenceType = "Sale",
                    ReferenceId = sale.SaleId
                };
                await _unitOfWork.JournalEntryRepository.AddAsync(journalEntry);
                await _unitOfWork.SaveChangesAsync();

                var lines = new List<JournalEntryLine>();

                // 4a. Debit Cash/Bank or Accounts Receivable
                if (paidAmount > 0)
                {
                    var cashAccount = await _unitOfWork.AccountingRepository.GetByIdAsync(Convert.ToInt32(paymentDto!.AccountId));
                    lines.Add(new JournalEntryLine
                    {
                        JournalEntryId = journalEntry.JournalEntryId,
                        AccountId = cashAccount.AccountId,
                        Debit = paidAmount,
                        Credit = 0,
                        Description = $"Payment received Invoice {sale.InvoiceNumber}"
                    });
                }

                if (sale.BalanceAmount > 0)
                {
                    // Credit sale not yet paid => Accounts Receivable
                    var receivableAccount = await _unitOfWork.FinancialAccountingRepository.GetByCodeAsync("1202");
                    lines.Add(new JournalEntryLine
                    {
                        JournalEntryId = journalEntry.JournalEntryId,
                        AccountId = receivableAccount.AccountId,
                        Debit = sale.BalanceAmount,
                        Credit = 0,
                        Description = $"Accounts Receivable Invoice {sale.InvoiceNumber}"
                    });
                }

                // 4b. Credit Sales Revenue (Net)
                var salesAccount = await _unitOfWork.FinancialAccountingRepository.GetByCodeAsync("4001");
                lines.Add(new JournalEntryLine
                {
                    JournalEntryId = journalEntry.JournalEntryId,
                    AccountId = salesAccount.AccountId,
                    Debit = 0,
                    Credit = totalSaleNet,
                    Description = $"Sales Revenue Invoice {sale.InvoiceNumber}"
                });

                // 4c. Credit Sales Tax Payable
                if (totalSaleTax > 0)
                {
                    var taxAccount = await _unitOfWork.FinancialAccountingRepository.GetByCodeAsync("2201");
                    lines.Add(new JournalEntryLine
                    {
                        JournalEntryId = journalEntry.JournalEntryId,
                        AccountId = taxAccount.AccountId,
                        Debit = 0,
                        Credit = totalSaleTax,
                        Description = $"Sales Tax Invoice {sale.InvoiceNumber}"
                    });
                }

                // 4d. Debit COGS
                var cogsAccount = await _unitOfWork.FinancialAccountingRepository.GetByCodeAsync("5001");
                lines.Add(new JournalEntryLine
                {
                    JournalEntryId = journalEntry.JournalEntryId,
                    AccountId = cogsAccount.AccountId,
                    Debit = totalCOGS,
                    Credit = 0,
                    Description = $"COGS Invoice {sale.InvoiceNumber}"
                });

                // 4e. Credit Inventory
                var inventoryAccount = await _unitOfWork.FinancialAccountingRepository.GetByCodeAsync("1201");
                lines.Add(new JournalEntryLine
                {
                    JournalEntryId = journalEntry.JournalEntryId,
                    AccountId = inventoryAccount.AccountId,
                    Debit = 0,
                    Credit = totalCOGS,
                    Description = $"Inventory reduction Invoice {sale.InvoiceNumber}"
                });

                await _unitOfWork.JournalEntryLineRepository.AddRangeAsync(lines);

                // 5️⃣ Update Account Balances
                foreach (var line in lines)
                {
                    var balance = await _unitOfWork.FinancialAccountingRepository
                        .GetByAccountAndFiscalYearAsync(line.AccountId, fiscalYear.FiscalYearId);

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
                        await _unitOfWork.AccountBalanceRepository.AddAsync(balance);
                        await _unitOfWork.SaveChangesAsync();
                    }

                    balance.DebitTotal += line.Debit ?? 0;
                    balance.CreditTotal += line.Credit ?? 0;
                    balance.ClosingBalance += (line.Debit ?? 0) - (line.Credit ?? 0);

                    await _unitOfWork.AccountBalanceRepository.UpdateAsync(balance);
                }

                await _unitOfWork.CommitTransactionAsync();
                return sale.SaleId;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }




        public async Task<string> GenerateNewSaleInvoiceNumberAsync()
        {
            // Lock the counter row for safe multi-user increment
            var counter = await _unitOfWork.InvoiceCounterRepository.GetForUpdateAsync();
            counter.LastNumber++;
            await _unitOfWork.SaveChangesAsync();

            return $"INV{counter.LastNumber:D3}";
        }

        //public async Task ProcessSaleReturnAsync(int saleId,List<ReturnLineItemDto> returnedItems,string reason,int processedBy,decimal tax=0,int accountId = 1,bool issueRefund = true)
        //{
        //    await _unitOfWork.BeginTransactionAsync();

        //    try
        //    {
        //        var sale = await _unitOfWork.SaleRepository
        //            .FirstOrDefaultAsync(s => s.SaleId == saleId, false);

        //        if (sale == null)
        //            throw new Exception($"Sale not found: {saleId}");

        //        // 1️⃣ Create ReturnMaster entry
        //        var returnMaster = new ReturnMaster
        //        {
        //            SaleID = saleId,
        //            Reason = reason,
        //            ProcessedBy = processedBy,
        //            ReturnDate = DateTime.Now
        //        };
        //        await _unitOfWork.ReturnMasterRepository.AddAsync(returnMaster);
        //        await _unitOfWork.SaveChangesAsync(); // get ReturnMasterID

        //        decimal totalRefund = 0;

        //        foreach (var item in returnedItems)
        //        {
        //            var saleDetail = await _unitOfWork.SaleDetailRepository
        //                .FirstOrDefaultAsync(sd => sd.SaleId == saleId && sd.ProductId == item.ProductId, false);

        //            if (saleDetail == null)
        //                throw new Exception($"SaleDetail not found for ProductID {item.ProductId}");

        //            // 2️⃣ Create ReturnDetail entry
        //            var returnDetail = new ReturnDetail
        //            {
        //                ReturnMasterID = returnMaster.ReturnMasterID,
        //                ProductID = item.ProductId,
        //                Quantity = item.Quantity,
        //                UnitPrice = saleDetail.UnitPrice
        //            };
        //            await _unitOfWork.ReturnDetailRepository.AddAsync(returnDetail);

        //            // 3️⃣ Update product stock
        //            var product = await _unitOfWork.ProductRepository
        //                .FirstOrDefaultAsync(p => p.ProductId == item.ProductId, false);
        //            product.UnitsInStock += Convert.ToInt16(item.Quantity);
        //            await _unitOfWork.ProductRepository.UpdateAsync(product);

        //            // 4️⃣ Adjust sale total
        //            sale.TotalAmount -= saleDetail.UnitPrice * item.Quantity;

        //            totalRefund += saleDetail.UnitPrice * item.Quantity;

        //            // 5️⃣ Optional refund
        //            if (issueRefund)
        //            {

        //                //  Update Account balance
        //                var account = await _unitOfWork.FinancialAccountRepository
        //                     .GetByIdAsync(Convert.ToInt32(accountId)); ;
        //                var paymentMethod = account.AccountName; // e.g., Cash, Bank
        //                // Record refund payment
        //                var payment = new Payment
        //                {
        //                    TransactionType = "Refund",
        //                    TransactionId = saleId,
        //                    Amount = saleDetail.UnitPrice * item.Quantity,
        //                    PaymentDate = DateTime.Now,
        //                    PaymentMethod = paymentMethod,
        //                    Notes = $"Refund for returned product {item.ProductId}"
        //                };
        //                await _unitOfWork.PaymentRepository.AddAsync(payment);

        //                //CAsh Accounting not used
        //                //if (account != null)
        //                //{
        //                //    account.Balance = (account.Balance ?? 0) - payment.Amount;
        //                //    await _unitOfWork.FinancialAccountRepository.UpdateAsync(account);
        //                //}
        //            }
        //        }

        //        // Update master with total refund
        //        returnMaster.TotalAmount = totalRefund + tax;
        //        await _unitOfWork.ReturnMasterRepository.UpdateAsync(returnMaster);

        //        // Update sale
        //        await _unitOfWork.SaleRepository.UpdateAsync(sale);

        //        // 6️⃣ Commit transaction
        //        await _unitOfWork.SaveChangesAsync();
        //        await _unitOfWork.CommitTransactionAsync();
        //    }
        //    catch
        //    {
        //        await _unitOfWork.RollbackTransactionAsync();
        //        throw;
        //    }
        //}
        public async Task ProcessSaleReturnAsync(
            int saleId,
            List<ReturnLineItemDto> returnedItems,
            string reason,
            int processedBy,
            decimal tax = 0,
            int accountId = 1,
            bool issueRefund = true)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // 1️⃣ Load Sale
                var sale = await _unitOfWork.SaleRepository
                    .FirstOrDefaultAsync(s => s.SaleId == saleId, true);
                if (sale == null)
                    throw new Exception($"Sale not found: {saleId}");

                // 2️⃣ Create ReturnMaster
                var returnMaster = new ReturnMaster
                {
                    SaleID = saleId,
                    Reason = reason,
                    ProcessedBy = processedBy,
                    ReturnDate = DateTime.Now
                };
                await _unitOfWork.ReturnMasterRepository.AddAsync(returnMaster);
                await _unitOfWork.SaveChangesAsync(); // get ReturnMasterID

                decimal totalRefund = 0;
                decimal totalCOGS = 0;

                foreach (var item in returnedItems)
                {
                    // 3️⃣ Load SaleDetail
                    var saleDetail = await _unitOfWork.SaleDetailRepository
                        .FirstOrDefaultAsync(sd => sd.SaleId == saleId && sd.ProductId == item.ProductId, true);
                    if (saleDetail == null)
                        throw new Exception($"SaleDetail not found for ProductID {item.ProductId}");

                    // 4️⃣ Load Product
                    var product = await _unitOfWork.ProductRepository
                        .FirstOrDefaultAsync(p => p.ProductId == item.ProductId, false);

                    // 5️⃣ Create ReturnDetail
                    var returnDetail = new ReturnDetail
                    {
                        ReturnMasterID = returnMaster.ReturnMasterID,
                        ProductID = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = saleDetail.UnitPrice
                    };
                    await _unitOfWork.ReturnDetailRepository.AddAsync(returnDetail);

                    // 6️⃣ Update product stock
                    product.UnitsInStock += Convert.ToInt16(item.Quantity);
                    await _unitOfWork.ProductRepository.UpdateAsync(product);

                    // 7️⃣ Update sale totals
                    var lineAmount = saleDetail.UnitPrice * item.Quantity;
                    sale.TotalAmount -= lineAmount;
                    totalRefund += lineAmount;
                    totalCOGS += item.Quantity * (product.CostPrice ?? 0);

                    // 8️⃣ Optional refund (only if amount > 0)
                    if (issueRefund && lineAmount + tax > 0)
                    {
                        var account = await _unitOfWork.AccountingRepository.GetByIdAsync(accountId);
                        var payment = new Payment
                        {
                            TransactionType = "SaleReturn",
                            TransactionId = saleId,
                            Amount = lineAmount + tax,
                            PaymentDate = DateTime.Now,
                            PaymentMethod = account?.AccountName,
                            PaymentType = account?.AccountName,
                            ReferenceType = "SaleReturn",
                            AccountId = account.AccountId,
                            CustomerId = sale.CustomerId,
                            Notes = $"Refund for returned product {item.ProductId}"
                        };
                        await _unitOfWork.FinancialAccountingRepository.AddPaymentAsync(payment); // safe: updates customer BalanceDue
                    }
                }

                // 9️⃣ Update return master
                returnMaster.TotalAmount = totalRefund + tax;
                await _unitOfWork.ReturnMasterRepository.UpdateAsync(returnMaster);

                // 10️⃣ Update Sale payment info (PaidAmount / BalanceAmount / PaymentStatus)
                var totalPaid = await _unitOfWork.PaymentRepository
                    .FindByCondition(p => p.TransactionType == "Sale" && p.TransactionId == saleId, true).ToListAsync();
                decimal paidAmount = totalPaid.Sum(p => p.Amount);

                sale.PaidAmount = paidAmount;
                sale.BalanceAmount = sale.TotalAmount - paidAmount;

                sale.PaymentStatus = paidAmount == 0
                    ? PaymentStatus.Unpaid
                    : (paidAmount < sale.TotalAmount ? PaymentStatus.Partial : PaymentStatus.Paid);

                await _unitOfWork.SaleRepository.UpdateAsync(sale);

                // 11️⃣ Create Journal Entry for Sale Return
                var fiscalYear = await _unitOfWork.FinancialAccountingRepository.GetCurrentFiscalYearAsync();
                var journalEntry = new JournalEntry
                {
                    FiscalYearId = fiscalYear.FiscalYearId,
                    EntryDate = DateTime.Now,
                    Description = $"Sale Return Invoice {sale.InvoiceNumber}",
                    ReferenceType = "SaleReturn",
                    ReferenceId = returnMaster.ReturnMasterID
                };
                await _unitOfWork.JournalEntryRepository.AddAsync(journalEntry);
                await _unitOfWork.SaveChangesAsync();

                var lines = new List<JournalEntryLine>();

                // 11a. Debit Sales Revenue (reverse revenue)
                var salesAccount = await _unitOfWork.FinancialAccountingRepository.GetByCodeAsync("4001");
                lines.Add(new JournalEntryLine
                {
                    JournalEntryId = journalEntry.JournalEntryId,
                    AccountId = salesAccount.AccountId,
                    Debit = totalRefund,
                    Credit = 0,
                    Description = $"Reverse Sales Revenue for Return {returnMaster.ReturnMasterID}"
                });

                // 11b. Credit Cash/Bank or Accounts Receivable
                if (issueRefund && totalRefund + tax > 0)
                {
                    var cashAccount = await _unitOfWork.AccountingRepository.GetByIdAsync(accountId);
                    lines.Add(new JournalEntryLine
                    {
                        JournalEntryId = journalEntry.JournalEntryId,
                        AccountId = cashAccount.AccountId,
                        Debit = 0,
                        Credit = totalRefund + tax,
                        Description = $"Cash/Bank refund for Return {returnMaster.ReturnMasterID}"
                    });
                }
                else
                {
                    var receivableAccount = await _unitOfWork.FinancialAccountingRepository.GetByCodeAsync("1202"); // Accounts Receivable
                    lines.Add(new JournalEntryLine
                    {
                        JournalEntryId = journalEntry.JournalEntryId,
                        AccountId = receivableAccount.AccountId,
                        Debit = 0,
                        Credit = totalRefund + tax,
                        Description = $"Accounts Receivable for Return {returnMaster.ReturnMasterID}"
                    });
                }

                // 11c. Debit Inventory (returned stock)
                var inventoryAccount = await _unitOfWork.FinancialAccountingRepository.GetByCodeAsync("1201");
                lines.Add(new JournalEntryLine
                {
                    JournalEntryId = journalEntry.JournalEntryId,
                    AccountId = inventoryAccount.AccountId,
                    Debit = totalCOGS,
                    Credit = 0,
                    Description = $"Inventory increase for Return {returnMaster.ReturnMasterID}"
                });

                // 11d. Credit COGS (reverse COGS)
                var cogsAccount = await _unitOfWork.FinancialAccountingRepository.GetByCodeAsync("5001");
                lines.Add(new JournalEntryLine
                {
                    JournalEntryId = journalEntry.JournalEntryId,
                    AccountId = cogsAccount.AccountId,
                    Debit = 0,
                    Credit = totalCOGS,
                    Description = $"Reverse COGS for Return {returnMaster.ReturnMasterID}"
                });

                await _unitOfWork.JournalEntryLineRepository.AddRangeAsync(lines);

                // 12️⃣ Update AccountBalances
                foreach (var line in lines)
                {
                    var balance = await _unitOfWork.FinancialAccountingRepository
                        .GetByAccountAndFiscalYearAsync(line.AccountId, fiscalYear.FiscalYearId);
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
                        await _unitOfWork.AccountBalanceRepository.AddAsync(balance);
                        await _unitOfWork.SaveChangesAsync();
                    }

                    balance.DebitTotal += Convert.ToDecimal(line.Debit);
                    balance.CreditTotal += Convert.ToDecimal(line.Credit);
                    balance.ClosingBalance += Convert.ToDecimal(line.Debit) - Convert.ToDecimal(line.Credit);

                    await _unitOfWork.AccountBalanceRepository.UpdateAsync(balance);
                }

                // 13️⃣ Commit Transaction
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }



        public async Task<InvoiceResponse> GetInvoiceBySaleIdAsync(int saleId)
        {
            var sale = await _unitOfWork.SqlQueryAsync<SaleDto>("EXEC GetSaleDetailsById @Id={0}", saleId);

            var saleDetails = await _unitOfWork.SqlQueryAsync<SaleDetailDto>("EXEC GetSalesDetailsBySaleId @Id={0}", saleId);
                
            var result = new InvoiceResponse
            {
                 Sale = sale.FirstOrDefault(),
                 SaleDetails =saleDetails
            };

            return result;
        }
    }
}
