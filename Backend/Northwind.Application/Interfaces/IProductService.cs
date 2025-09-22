using Northwind.Application.Common;
using Northwind.Application.DTOs;
using Northwind.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllAsync();
        Task<IEnumerable<ProductDto>> GetAllWithIncludesAsync();
        Task<ProductDto?> GetByIdAsync(int id);
        Task<ProductDto> CreateAsync(ProductDto productDto);
        Task<bool> UpdateAsync(ProductDto productDto);
        Task<bool> DeleteAsync(int id);
        Task<List<ProductForInventory>> GetInventoryListAsync(string? searchTerm = null);
        Task<bool> AdjustStockAsync(StockAdjustmentRequest request);
        Task<List<ProductForInventory>> GetLowStockProductListAsync();
        Task<ProductDto?> GetByBarcodeAsync(string barcode);
    }
}
