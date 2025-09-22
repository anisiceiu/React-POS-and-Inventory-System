using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Northwind.Application.Common;
using Northwind.Application.DTOs;
using Northwind.Application.Interfaces;
using Northwind.Core.Entities;
using Northwind.Core.Interfaces;
using Northwind.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ProductDto?> GetByBarcodeAsync(string barcode)
        {
            var product = await _unitOfWork.ProductRepository
                .FirstOrDefaultAsync(p => p.Barcode == barcode,false);

            return _mapper.Map<ProductDto>(product);
        }
        public async Task<List<ProductForInventory>> GetInventoryListAsync(string? searchTerm=null)
        {
            var result = await _unitOfWork.SqlQueryAsync<ProductForInventory>("EXEC GetInventoryList @SearchTerm={0}", searchTerm);

            return result;
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var products = await _unitOfWork.ProductRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<IEnumerable<ProductDto>> GetAllWithIncludesAsync()
        {
            var products = await _unitOfWork.ProductRepository.GetAllWithIncludesAsync("Category", "Supplier");
            if (products == null || !products.Any())
            {
                return Enumerable.Empty<ProductDto>();
            }
            else
            {
                var productDTOs = products.Select(p =>
                new ProductDto
                {
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category?.Name,
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    QuantityPerUnit = p.QuantityPerUnit,
                    Discontinued = p.Discontinued,
                    ReorderLevel = p.ReorderLevel,
                    SupplierId = p.SupplierId,
                    SupplierName = p.Supplier?.Name,
                    UnitPrice = p.UnitPrice,
                    UnitsInStock = p.UnitsInStock,
                    UnitsOnOrder = p.UnitsOnOrder,
                    TaxRate = p.TaxRate
                }).OrderBy(p => p.ProductName).ToList();

                return productDTOs;
            }

        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var product = await _unitOfWork.ProductRepository.GetByIdAsync(id);
            return product == null ? null : _mapper.Map<ProductDto>(product);
        }

        public async Task<ProductDto> CreateAsync(ProductDto productDto)
        {
            var product = _mapper.Map<Product>(productDto);
            var category = await _unitOfWork.CategoryRepository.GetByIdAsync(Convert.ToInt32(productDto.CategoryId));
            if (category != null)
            {
                product.Category = category;
            }
            var supplier = await _unitOfWork.SupplierRepository.GetByIdAsync(Convert.ToInt32(productDto.SupplierId));
            if (supplier != null)
            {
                product.Supplier = supplier;
            }
            await _unitOfWork.ProductRepository.AddAsync(product);
            await _unitOfWork.SaveChangesAsync(); // persist changes
            return _mapper.Map<ProductDto>(product);
        }

        public async Task<bool> UpdateAsync(ProductDto productDto)
        {
            var product = _mapper.Map<Product>(productDto);
            await _unitOfWork.ProductRepository.UpdateAsync(product);
            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _unitOfWork.ProductRepository.GetByIdAsync(id);
            if (product == null) return false;
            await _unitOfWork.ProductRepository.DeleteAsync(product);
            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0;
        }

        //public async Task<bool> AdjustStockAsync(StockAdjustmentRequest request)
        //{
        //    try
        //    {
        //        // ✅ Start transaction
        //        await _unitOfWork.BeginTransactionAsync();

        //        // 1️⃣ Get product
        //        var product = await _unitOfWork.ProductRepository
        //            .FirstOrDefaultAsync(p => p.ProductId == request.ProductId,false);

        //        if (product == null)
        //            throw new Exception("Product not found.");

        //        // 2️⃣ Update stock
        //        product.UnitsInStock = (short)((product.UnitsInStock ?? 0) + request.AdjustmentQty);

        //        if (product.UnitsInStock < 0)
        //            throw new Exception("Stock cannot be negative.");

        //        await _unitOfWork.ProductRepository.UpdateAsync(product);

        //        // 3️⃣ Insert transaction log
        //        var transaction = new InventoryTransaction
        //        {
        //            ProductId = request.ProductId,
        //            Quantity = request.AdjustmentQty,
        //            Notes = request.Reason,
        //            TransactionDate = DateTime.UtcNow,
        //            TransactionType = request.AdjustmentQty > 0 ? "ADJUSTMENT_IN" : "ADJUSTMENT_OUT"
        //        };
        //        await _unitOfWork.InventoryTransactionRepository.AddAsync(transaction);

        //        // 4️⃣ Commit transaction
        //        await _unitOfWork.CommitTransactionAsync();

        //        return true;
        //    }
        //    catch
        //    {
        //        // ❌ Rollback if any error
        //        await _unitOfWork.RollbackTransactionAsync();
        //        throw;
        //    }
        //}

        public async Task<bool> AdjustStockAsync(StockAdjustmentRequest request)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // 1️⃣ Get product
                var product = await _unitOfWork.ProductRepository
                    .FirstOrDefaultAsync(p => p.ProductId == request.ProductId, false);

                if (product == null)
                    throw new Exception("Product not found.");

                decimal totalValue = (product.CostPrice ?? 0) * Math.Abs(request.AdjustmentQty);

                // 2️⃣ Update product stock
                product.UnitsInStock = ((product.UnitsInStock) + request.AdjustmentQty);
                if (product.UnitsInStock < 0)
                    throw new Exception("Stock cannot be negative.");

                await _unitOfWork.ProductRepository.UpdateAsync(product);

                // 3️⃣ Insert inventory transaction
                var inventoryTransaction = new InventoryTransaction
                {
                    ProductId = request.ProductId,
                    Quantity = request.AdjustmentQty,
                    TransactionType = request.AdjustmentQty > 0 ? "ADJUSTMENT_IN" : "ADJUSTMENT_OUT",
                    TransactionDate = DateTime.Now,
                    Notes = request.Reason
                };
                await _unitOfWork.InventoryTransactionRepository.AddAsync(inventoryTransaction);
                await _unitOfWork.SaveChangesAsync(); // to get TransactionId

                // 4️⃣ Create Journal Entry
                var fiscalYear = await _unitOfWork.FinancialAccountingRepository.GetCurrentFiscalYearAsync();
                var journalEntry = new JournalEntry
                {
                    FiscalYearId = fiscalYear.FiscalYearId,
                    EntryDate = DateTime.Now,
                    Description = $"Stock Adjustment for Product {product.ProductName}",
                    ReferenceType = "StockAdjustment",
                    ReferenceId = inventoryTransaction.TransactionId
                };
                await _unitOfWork.JournalEntryRepository.AddAsync(journalEntry);
                await _unitOfWork.SaveChangesAsync();

                var lines = new List<JournalEntryLine>();

                // Accounts
                var inventoryAccount = await _unitOfWork.FinancialAccountingRepository.GetByCodeAsync("1201"); // Inventory
                var adjustmentAccount = await _unitOfWork.FinancialAccountingRepository.GetByCodeAsync("6001"); // Stock Adjustment/Expense

                if (request.AdjustmentQty > 0)
                {
                    // Stock IN: Debit Inventory, Credit Adjustment (gain)
                    lines.Add(new JournalEntryLine
                    {
                        JournalEntryId = journalEntry.JournalEntryId,
                        AccountId = inventoryAccount.AccountId,
                        Debit = totalValue,
                        Credit = 0,
                        Description = $"Stock Increase for Product {product.ProductName}"
                    });
                    lines.Add(new JournalEntryLine
                    {
                        JournalEntryId = journalEntry.JournalEntryId,
                        AccountId = adjustmentAccount.AccountId,
                        Debit = 0,
                        Credit = totalValue,
                        Description = $"Stock Adjustment Credit for Product {product.ProductName}"
                    });
                }
                else
                {
                    // Stock OUT: Credit Inventory, Debit Adjustment (loss)
                    lines.Add(new JournalEntryLine
                    {
                        JournalEntryId = journalEntry.JournalEntryId,
                        AccountId = inventoryAccount.AccountId,
                        Debit = 0,
                        Credit = totalValue,
                        Description = $"Stock Decrease for Product {product.ProductName}"
                    });
                    lines.Add(new JournalEntryLine
                    {
                        JournalEntryId = journalEntry.JournalEntryId,
                        AccountId = adjustmentAccount.AccountId,
                        Debit = totalValue,
                        Credit = 0,
                        Description = $"Stock Adjustment Debit for Product {product.ProductName}"
                    });
                }

                await _unitOfWork.JournalEntryLineRepository.AddRangeAsync(lines);

                // 5️⃣ Update AccountBalances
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

                // 6️⃣ Commit transaction
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                return true;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<List<ProductForInventory>> GetLowStockProductListAsync()
        {
            var result = await _unitOfWork.SqlQueryAsync<ProductForInventory>("EXEC GetLowStockProductList");

            return result;
        }
    }
}
