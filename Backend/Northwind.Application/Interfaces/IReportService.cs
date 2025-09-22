using Northwind.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.Interfaces
{
    public interface IReportService
    {
        Task<List<SalesOrPurchaseReportDto>> GetSalesReportAsync(DateTime? startDate = null,DateTime? endDate = null,int? productId = null,int? categoryId = null);
        Task<List<SalesOrPurchaseReportDto>> GetPurchaseReportAsync(DateTime? startDate = null, DateTime? endDate = null, int? productId = null, int? categoryId = null);
        Task<List<InventoryReportDto>> GetInventoryReportAsync(DateTime? startDate = null, DateTime? endDate = null, int? productId = null, int? categoryId = null);
    }
}
