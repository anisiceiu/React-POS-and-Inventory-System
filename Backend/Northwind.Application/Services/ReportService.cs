using AutoMapper;
using Microsoft.Data.SqlClient;
using Northwind.Application.DTOs;
using Northwind.Application.Interfaces;
using Northwind.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.Services
{
    public class ReportService:IReportService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ReportService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<SalesOrPurchaseReportDto>> GetSalesReportAsync(DateTime? startDate = null, DateTime? endDate = null, int? productId = null, int? categoryId = null)
        {
            var startParam = new SqlParameter("@StartDate", startDate ?? (object)DBNull.Value);
            var endParam = new SqlParameter("@EndDate", endDate ?? (object)DBNull.Value);
            var productParam = new SqlParameter("@ProductId", productId ?? (object)DBNull.Value);
            var categoryParam = new SqlParameter("@CategoryId", categoryId ?? (object)DBNull.Value);
            var result = await _unitOfWork.SqlQueryAsync<SalesOrPurchaseReportDto>("EXEC sp_GetSalesReportUnified @StartDate, @EndDate, @ProductId, @CategoryId",
            startParam, endParam, productParam, categoryParam);

            return result;
        }

        public async Task<List<SalesOrPurchaseReportDto>> GetPurchaseReportAsync(DateTime? startDate = null, DateTime? endDate = null, int? productId = null, int? categoryId = null)
        {
            var startParam = new SqlParameter("@StartDate", startDate ?? (object)DBNull.Value);
            var endParam = new SqlParameter("@EndDate", endDate ?? (object)DBNull.Value);
            var productParam = new SqlParameter("@ProductId", productId ?? (object)DBNull.Value);
            var categoryParam = new SqlParameter("@CategoryId", categoryId ?? (object)DBNull.Value);
            var result = await _unitOfWork.SqlQueryAsync<SalesOrPurchaseReportDto>("EXEC sp_GetPurchaseReportUnified @StartDate, @EndDate, @ProductId, @CategoryId",
            startParam, endParam, productParam, categoryParam);

            return result;
        }

        public async Task<List<InventoryReportDto>> GetInventoryReportAsync(DateTime? startDate = null, DateTime? endDate = null, int? productId = null, int? categoryId = null)
        {
            var startParam = new SqlParameter("@StartDate", startDate ?? (object)DBNull.Value);
            var endParam = new SqlParameter("@EndDate", endDate ?? (object)DBNull.Value);
            var productParam = new SqlParameter("@ProductId", productId ?? (object)DBNull.Value);
            var categoryParam = new SqlParameter("@CategoryId", categoryId ?? (object)DBNull.Value);
            var result = await _unitOfWork.SqlQueryAsync<InventoryReportDto>("EXEC sp_GetInventoryReportUnified @StartDate, @EndDate, @ProductId, @CategoryId",
            startParam, endParam, productParam, categoryParam);

            return result;
        }
    }
}
