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
    public class PurchaseService : IPurchaseService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PurchaseService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<PurchaseDto>> SearchPurchasesAsync(string supplierName = null, string supplierPhone = null, string invoiceNumber = null)
        {
            var sql = "EXEC [dbo].[SearchPurchases] @SupplierName={0}, @SupplierPhone={1}, @InvoiceNumber={2}";

            var results = await _unitOfWork.SqlQueryAsync<PurchaseDto>(sql, supplierName, supplierPhone, invoiceNumber);

            return results;
        }

        public async Task<IEnumerable<PurchaseDto>> GetAllAsync()
        {
            var purchases = await _unitOfWork.SqlQueryAsync<PurchaseDto>("EXEC GetPurchaseWithDetails");
            return purchases;
        }

        public async Task<PurchaseDto?> GetByIdAsync(int id)
        {
            var purchase = await _unitOfWork.PurchaseRepository.GetByIdAsync(id);
            return purchase == null ? null : _mapper.Map<PurchaseDto>(purchase);
        }

        public async Task<PurchaseDto> CreateAsync(PurchaseDto purchaseDto)
        {
            var purchase = _mapper.Map<Purchase>(purchaseDto);
            await _unitOfWork.PurchaseRepository.AddAsync(purchase);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<PurchaseDto>(purchase);
        }

        public async Task<bool> UpdateAsync(PurchaseDto purchaseDto)
        {
            var purchase = _mapper.Map<Purchase>(purchaseDto);
            await _unitOfWork.PurchaseRepository.UpdateAsync(purchase);
            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var purchase = await _unitOfWork.PurchaseRepository.GetByIdAsync(id);
            if (purchase == null) return false;
            await _unitOfWork.PurchaseRepository.DeleteAsync(purchase);
            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0;
        }

        //public async Task ProcessPurchaseAsync(PurchaseDto purchaseDto, List<PurchaseDetailDto> itemsDto, PaymentDto paymentDto)
        //{
        //    await _unitOfWork.BeginTransactionAsync();
        //    try
        //    {
        //        var purchase = _mapper.Map<Purchase>(purchaseDto);
        //        var items = _mapper.Map<List<PurchaseDetail>>(itemsDto);
        //        var payment = _mapper.Map<Payment>(paymentDto);

        //        // 1. Insert Purchase (header)
        //        purchase.PurchaseInvoiceNumber = await GenerateNewPurchaseInvoiceNumberAsync();
        //        await _unitOfWork.PurchaseRepository.AddAsync(purchase);
        //        await _unitOfWork.SaveChangesAsync();

        //        // 2. Insert PurchaseItems & update Inventory
        //        foreach (var item in items)
        //        {
        //            item.PurchaseId = purchase.PurchaseId;
        //            await _unitOfWork.PurchaseDetailRepository.AddAsync(item);

        //            // Inventory IN
        //            var inventoryTransaction = new InventoryTransaction
        //            {
        //                ProductId = item.ProductId,
        //                TransactionType = "Purchase",
        //                Quantity = item.Quantity, // Stock IN
        //                UnitCost = item.UnitPrice,
        //                TransactionDate = DateTime.Now,
        //                ReferenceId= purchase.PurchaseId,
        //                Notes = $"Purchased from Supplier {purchase.SupplierId}"
        //            };
        //            await _unitOfWork.InventoryTransactionRepository.AddAsync(inventoryTransaction);

        //            //6.product
        //            var product = await _unitOfWork.ProductRepository.GetByIdAsync(Convert.ToInt32(item.ProductId));
        //            product.UnitsInStock += (short)item.Quantity;
        //            await _unitOfWork.ProductRepository.UpdateAsync(product);
        //        }

        //        // 3. Record Payment
        //        payment.TransactionType = "Purchase";
        //        payment.TransactionId = purchase.PurchaseId;
        //        payment.PaymentDate = DateTime.Now;
        //        await _unitOfWork.PaymentRepository.AddAsync(payment);

        //        // 4. Update Account (Cash/Bank) Cash Accounting code not used here
        //        //var account = await _unitOfWork.FinancialAccountRepository.GetByIdAsync(Convert.ToInt32(paymentDto.AccountId));
        //        //account.Balance -= payment.Amount; // Cash/Bank decreases
        //        //await _unitOfWork.FinancialAccountRepository.UpdateAsync(account);

        //        // Commit transaction
        //        await _unitOfWork.CommitTransactionAsync();
        //    }
        //    catch
        //    {
        //        await _unitOfWork.RollbackTransactionAsync();
        //        throw;
        //    }
        //}

        public async Task<int> ProcessPurchaseAsync(
           PurchaseDto purchaseDto,
           List<PurchaseDetailDto> itemsDto,
           PaymentDto? paymentDto = null)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                // Map DTOs to entities
                var purchase = _mapper.Map<Purchase>(purchaseDto);
                var items = _mapper.Map<List<PurchaseDetail>>(itemsDto);

                // 1️⃣ Insert Purchase header
                purchase.PurchaseInvoiceNumber = await GenerateNewPurchaseInvoiceNumberAsync();
                purchase.PaidAmount = 0;
                purchase.BalanceAmount = 0;
                await _unitOfWork.PurchaseRepository.AddAsync(purchase);
                await _unitOfWork.SaveChangesAsync();

                decimal totalPurchaseAmount = 0;

                // 2️⃣ Insert Purchase Items & update Inventory
                foreach (var item in items)
                {
                    item.PurchaseId = purchase.PurchaseId;

                    // Ensure TaxAmount is calculated per item
                    item.TaxAmount = (item.TaxRate / 100) * (item.UnitPrice * item.Quantity);

                    await _unitOfWork.PurchaseDetailRepository.AddAsync(item);

                    // Inventory transaction
                    var inventoryTransaction = new InventoryTransaction
                    {
                        ProductId = item.ProductId,
                        TransactionType = "Purchase",
                        Quantity = item.Quantity,
                        UnitCost = item.UnitPrice,
                        TransactionDate = DateTime.Now,
                        ReferenceId = purchase.PurchaseId,
                        Notes = $"Purchased from Supplier {purchase.SupplierId}"
                    };
                    await _unitOfWork.InventoryTransactionRepository.AddAsync(inventoryTransaction);

                    // Update product stock and cost price
                    var product = await _unitOfWork.ProductRepository.GetByIdAsync(Convert.ToInt32(item.ProductId));
                    if (product.CostPrice.HasValue)
                    {
                        product.CostPrice = ((product.UnitsInStock * product.CostPrice.Value) + (item.Quantity * item.UnitPrice))
                                            / (product.UnitsInStock + item.Quantity);
                    }
                    else
                    {
                        product.CostPrice = item.UnitPrice;
                    }
                    product.UnitsInStock += item.Quantity;
                    await _unitOfWork.ProductRepository.UpdateAsync(product);

                    totalPurchaseAmount += (item.Quantity * item.UnitPrice) + item.TaxAmount;
                }

                // 3️⃣ Update Purchase amounts
                purchase.BalanceAmount = totalPurchaseAmount;
                purchase.PaymentStatus = PaymentStatus.Unpaid;
                await _unitOfWork.PurchaseRepository.UpdateAsync(purchase);

                // 4️⃣ Process payment (if any)
                bool isCashPurchase = paymentDto != null && paymentDto.Amount > 0;
                if (isCashPurchase)
                {
                    var payment = _mapper.Map<Payment>(paymentDto);
                    payment.TransactionType = "Purchase";
                    payment.TransactionId = purchase.PurchaseId;
                    payment.PaymentDate = DateTime.Now;
                    payment.ReferenceType = "Purchase";
                    payment.PaymentType = payment.PaymentMethod;

                    await _unitOfWork.FinancialAccountingRepository.AddPaymentAsync(payment);
                }
                else if (purchase.SupplierId.HasValue) // credit purchase
                {
                    var supplier = await _unitOfWork.SupplierRepository.GetByIdAsync(purchase.SupplierId.Value);
                    supplier.BalanceDue += totalPurchaseAmount;
                    await _unitOfWork.SupplierRepository.UpdateAsync(supplier);
                }

                // 5️⃣ Accounting Journal Entry
                var fiscalYear = await _unitOfWork.FinancialAccountingRepository.GetCurrentFiscalYearAsync();
                var journalEntry = new JournalEntry
                {
                    FiscalYearId = fiscalYear.FiscalYearId,
                    EntryDate = DateTime.Now,
                    Description = $"Purchase Invoice {purchase.PurchaseInvoiceNumber}",
                    ReferenceType = "Purchase",
                    ReferenceId = purchase.PurchaseId
                };
                await _unitOfWork.JournalEntryRepository.AddAsync(journalEntry);
                await _unitOfWork.SaveChangesAsync();

                var lines = new List<JournalEntryLine>();

                // Debit Inventory (includes VAT)
                var inventoryAccount = await _unitOfWork.FinancialAccountingRepository.GetByCodeAsync("1201");
                lines.Add(new JournalEntryLine
                {
                    JournalEntryId = journalEntry.JournalEntryId,
                    AccountId = inventoryAccount.AccountId,
                    Debit = totalPurchaseAmount,
                    Credit = 0,
                    Description = $"Inventory increase Invoice {purchase.PurchaseInvoiceNumber}"
                });

                if (isCashPurchase)
                {
                    var cashAccount = await _unitOfWork.AccountingRepository.GetByIdAsync(Convert.ToInt32(paymentDto.AccountId));
                    lines.Add(new JournalEntryLine
                    {
                        JournalEntryId = journalEntry.JournalEntryId,
                        AccountId = cashAccount.AccountId,
                        Debit = 0,
                        Credit = totalPurchaseAmount,
                        Description = $"Cash payment for Purchase Invoice {purchase.PurchaseInvoiceNumber}"
                    });
                }
                else
                {
                    var payableAccount = await _unitOfWork.FinancialAccountingRepository.GetByCodeAsync("2001");
                    lines.Add(new JournalEntryLine
                    {
                        JournalEntryId = journalEntry.JournalEntryId,
                        AccountId = payableAccount.AccountId,
                        Debit = 0,
                        Credit = totalPurchaseAmount,
                        Description = $"Accounts Payable Invoice {purchase.PurchaseInvoiceNumber}"
                    });
                }

                await _unitOfWork.JournalEntryLineRepository.AddRangeAsync(lines);

                // 6️⃣ Update AccountBalances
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
                return purchase.PurchaseId;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }


        public async Task<string> GenerateNewPurchaseInvoiceNumberAsync()
        {
            var counter = await _unitOfWork.PurchaseInvoiceCounterRepository.GetForUpdateAsync();
            counter.LastNumber++;
            await _unitOfWork.SaveChangesAsync();

            return $"PINV{counter.LastNumber:D3}";
        }

        //public async Task ProcessPurchaseReturnAsync(
        //                int purchaseId,
        //                List<PurchaseReturnLineItemDto> returnedItems,
        //                string reason,
        //                int processedBy,
        //                decimal tax = 0,
        //                int accountId = 1,
        //                bool issueRefund = true)
        //{
        //    await _unitOfWork.BeginTransactionAsync();

        //    try
        //    {
        //        var purchase = await _unitOfWork.PurchaseRepository
        //            .FirstOrDefaultAsync(p => p.PurchaseId == purchaseId, false);

        //        if (purchase == null)
        //            throw new Exception($"Purchase not found: {purchaseId}");

        //        // 1️⃣ Create PurchaseReturnMaster
        //        var returnMaster = new PurchaseReturnMaster
        //        {
        //            PurchaseID = purchaseId,
        //            Reason = reason,
        //            ProcessedBy = processedBy,
        //            ReturnDate = DateTime.Now
        //        };
        //        await _unitOfWork.PurchaseReturnMasterRepository.AddAsync(returnMaster);
        //        await _unitOfWork.SaveChangesAsync(); // to get ReturnMasterID

        //        decimal totalRefund = 0;

        //        foreach (var item in returnedItems)
        //        {
        //            var purchaseDetail = await _unitOfWork.PurchaseDetailRepository
        //                .FirstOrDefaultAsync(pd => pd.PurchaseId == purchaseId && pd.ProductId == item.ProductId, false);

        //            if (purchaseDetail == null)
        //                throw new Exception($"PurchaseDetail not found for ProductID {item.ProductId}");

        //            // 2️⃣ Create PurchaseReturnDetail
        //            var returnDetail = new PurchaseReturnDetail
        //            {
        //                PurchaseReturnMasterID = returnMaster.PurchaseReturnMasterID,
        //                ProductID = item.ProductId,
        //                Quantity = item.Quantity,
        //                UnitPrice = purchaseDetail.UnitPrice
        //            };
        //            await _unitOfWork.PurchaseReturnDetailRepository.AddAsync(returnDetail);

        //            // 3️⃣ Update Product stock (decrease)
        //            var product = await _unitOfWork.ProductRepository
        //                .FirstOrDefaultAsync(p => p.ProductId == item.ProductId, false);
        //            product.UnitsInStock -= Convert.ToInt16(item.Quantity);
        //            await _unitOfWork.ProductRepository.UpdateAsync(product);

        //            // 4️⃣ Adjust purchase total amount
        //            purchase.TotalAmount -= purchaseDetail.UnitPrice * item.Quantity;

        //            totalRefund += purchaseDetail.UnitPrice * item.Quantity;

        //            // 5️⃣ Record refund in Payment table as "SupplierRefund"
        //            if (issueRefund)
        //            {
        //                // Update Account balance
        //                var account = await _unitOfWork.FinancialAccountRepository
        //                     .GetByIdAsync(Convert.ToInt32(accountId));
        //                var paymentMethod = account.AccountName; // e.g., Cash, Bank

        //                var payment = new Payment
        //                {
        //                    TransactionType = "SupplierRefund", // mark as supplier refund
        //                    TransactionId = purchaseId,        // link to purchase
        //                    Amount = purchaseDetail.UnitPrice * item.Quantity,
        //                    PaymentDate = DateTime.Now,
        //                    PaymentMethod = paymentMethod,
        //                    Notes = $"Refund for returned product {item.ProductId}"
        //                };
        //                await _unitOfWork.PaymentRepository.AddAsync(payment);

        //                //Cash Accounting code not used here
        //                //if (account != null)
        //                //{
        //                //    account.Balance = (account.Balance ?? 0) - payment.Amount;
        //                //    await _unitOfWork.FinancialAccountRepository.UpdateAsync(account);
        //                //}
        //            }
        //        }

        //        // Update master with total refund
        //        returnMaster.TotalAmount = totalRefund + tax;
        //        await _unitOfWork.PurchaseReturnMasterRepository.UpdateAsync(returnMaster);

        //        // Update purchase
        //        await _unitOfWork.PurchaseRepository.UpdateAsync(purchase);

        //        await _unitOfWork.SaveChangesAsync();
        //        await _unitOfWork.CommitTransactionAsync();
        //    }
        //    catch
        //    {
        //        await _unitOfWork.RollbackTransactionAsync();
        //        throw;
        //    }
        //}

        public async Task ProcessPurchaseReturnAsync(
            int purchaseId,
            List<PurchaseReturnLineItemDto> returnedItems,
            string reason,
            int processedBy,
            string paymentType,
            decimal tax = 0,
            int accountId = 1,
            bool issueRefund = true)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // 1️⃣ Load Purchase
                var purchase = await _unitOfWork.PurchaseRepository
                    .FirstOrDefaultAsync(p => p.PurchaseId == purchaseId, true);
                if (purchase == null)
                    throw new Exception($"Purchase not found: {purchaseId}");

                // 2️⃣ Create PurchaseReturnMaster
                var returnMaster = new PurchaseReturnMaster
                {
                    PurchaseID = purchaseId,
                    Reason = reason,
                    ProcessedBy = processedBy,
                    ReturnDate = DateTime.Now
                };
                await _unitOfWork.PurchaseReturnMasterRepository.AddAsync(returnMaster);
                await _unitOfWork.SaveChangesAsync();

                decimal totalReturnAmount = 0;
                decimal totalCOGS = 0;

                foreach (var item in returnedItems)
                {
                    // 3️⃣ Load original PurchaseDetail
                    var purchaseDetail = await _unitOfWork.PurchaseDetailRepository
                        .FirstOrDefaultAsync(pd => pd.PurchaseId == purchaseId && pd.ProductId == item.ProductId, false);
                    if (purchaseDetail == null)
                        throw new Exception($"PurchaseDetail not found for ProductID {item.ProductId}");

                    // 4️⃣ Load Product
                    var product = await _unitOfWork.ProductRepository
                        .FirstOrDefaultAsync(p => p.ProductId == item.ProductId, false);
                    if (product.UnitsInStock < item.Quantity)
                        throw new Exception($"Not enough stock for Product {product.ProductId}");

                    // 5️⃣ Create PurchaseReturnDetail
                    var returnDetail = new PurchaseReturnDetail
                    {
                        PurchaseReturnMasterID = returnMaster.PurchaseReturnMasterID,
                        ProductID = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = purchaseDetail.UnitPrice
                    };
                    await _unitOfWork.PurchaseReturnDetailRepository.AddAsync(returnDetail);

                    // 6️⃣ Update Product Stock
                    product.UnitsInStock -= Convert.ToInt16(item.Quantity);
                    await _unitOfWork.ProductRepository.UpdateAsync(product);

                    // 7️⃣ Accumulate totals
                    var lineAmount = purchaseDetail.UnitPrice * item.Quantity;
                    totalReturnAmount += lineAmount;
                    totalCOGS += item.Quantity * (product.CostPrice ?? 0);

                    // 8️⃣ Optional refund
                    if (issueRefund)
                    {
                        var payment = new Payment
                        {
                            TransactionType = "PurchaseReturn",
                            TransactionId = purchaseId,
                            Amount = lineAmount + tax,
                            PaymentDate = DateTime.Now,
                            ReferenceType = "PurchaseReturn",
                            AccountId = accountId,
                            SupplierId = purchase.SupplierId,
                            PaymentType = paymentType,
                            PaymentMethod = paymentType,
                            Notes = $"Refund for returned product {item.ProductId}"
                        };
                        await _unitOfWork.FinancialAccountingRepository.AddPaymentAsync(payment); // safely updates supplier BalanceDue
                    }

                    // 9️⃣ Adjust Purchase Total
                    purchase.TotalAmount -= lineAmount;
                }

                returnMaster.TotalAmount = totalReturnAmount + tax;
                await _unitOfWork.PurchaseReturnMasterRepository.UpdateAsync(returnMaster);

                // 10️⃣ Update Purchase Payment Info
                var totalPaid = await _unitOfWork.PaymentRepository
                    .FindByCondition(p => p.TransactionType == "Purchase" && p.TransactionId == purchase.PurchaseId, false)
                    .ToListAsync();
                decimal paidAmount = totalPaid.Sum(p => p.Amount);

                purchase.PaidAmount = paidAmount;
                purchase.BalanceAmount = purchase.TotalAmount - paidAmount;
                purchase.PaymentStatus = paidAmount == 0
                    ? PaymentStatus.Unpaid
                    : (paidAmount < purchase.TotalAmount ? PaymentStatus.Partial : PaymentStatus.Paid);

                await _unitOfWork.PurchaseRepository.UpdateAsync(purchase);

                // 11️⃣ Create Journal Entry
                var fiscalYear = await _unitOfWork.FinancialAccountingRepository.GetCurrentFiscalYearAsync();
                var journalEntry = new JournalEntry
                {
                    FiscalYearId = fiscalYear.FiscalYearId,
                    EntryDate = DateTime.Now,
                    Description = $"Purchase Return {returnMaster.PurchaseReturnMasterID}",
                    ReferenceType = "PurchaseReturn",
                    ReferenceId = returnMaster.PurchaseReturnMasterID
                };
                await _unitOfWork.JournalEntryRepository.AddAsync(journalEntry);
                await _unitOfWork.SaveChangesAsync();

                var lines = new List<JournalEntryLine>();

                // 12️⃣ Debit Accounts Payable
                var payableAccount = await _unitOfWork.FinancialAccountingRepository.GetByCodeAsync("2001");
                lines.Add(new JournalEntryLine
                {
                    JournalEntryId = journalEntry.JournalEntryId,
                    AccountId = payableAccount.AccountId,
                    Debit = totalReturnAmount + tax,
                    Credit = 0,
                    Description = $"Reduce Accounts Payable for Purchase Return {returnMaster.PurchaseReturnMasterID}"
                });

                // 13️⃣ Credit Inventory (COGS)
                var inventoryAccount = await _unitOfWork.FinancialAccountingRepository.GetByCodeAsync("1201");
                lines.Add(new JournalEntryLine
                {
                    JournalEntryId = journalEntry.JournalEntryId,
                    AccountId = inventoryAccount.AccountId,
                    Debit = 0,
                    Credit = totalCOGS,
                    Description = $"Inventory decrease for Purchase Return {returnMaster.PurchaseReturnMasterID}"
                });

                // 14️⃣ Credit Cash/Bank if refund issued
                if (issueRefund)
                {
                    var cashAccount = await _unitOfWork.AccountingRepository.GetByIdAsync(accountId);
                    lines.Add(new JournalEntryLine
                    {
                        JournalEntryId = journalEntry.JournalEntryId,
                        AccountId = cashAccount.AccountId,
                        Debit = 0,
                        Credit = totalReturnAmount + tax,
                        Description = $"Cash/Bank paid to Supplier for Purchase Return {returnMaster.PurchaseReturnMasterID}"
                    });
                }

                await _unitOfWork.JournalEntryLineRepository.AddRangeAsync(lines);

                // 15️⃣ Update Account Balances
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

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }




        public async Task<PurchaseInvoiceResponse> GetInvoiceByPurchaseIdAsync(int purchaseId)
        {
            var purchase = await _unitOfWork.SqlQueryAsync<PurchaseDto>("EXEC GetPurchaseDetailsById @Id={0}", purchaseId);

            var purchaseDetails = await _unitOfWork.SqlQueryAsync<PurchaseDetailDto>("EXEC GetPurchasesDetailsByPurchaseId @Id={0}", purchaseId);

            var result = new PurchaseInvoiceResponse
            {
                 Purchase = purchase.FirstOrDefault(),
                 PurchaseDetails = purchaseDetails
            };

            return result;
        }


    }
}
