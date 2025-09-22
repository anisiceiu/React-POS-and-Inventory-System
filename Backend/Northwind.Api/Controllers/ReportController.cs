using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Northwind.Application.Common;
using Northwind.Application.DTOs;
using Northwind.Application.Interfaces;
using Northwind.Core.Entities;

namespace Northwind.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReportController : ControllerBase
    {
        private readonly IReportService  _reportService;
        private readonly IFinancialAccountService  _financialAccountService;
        public ReportController(IReportService  reportService, IFinancialAccountService financialAccountService)
        {
            _reportService = reportService;
            _financialAccountService = financialAccountService;
        }

        [HttpPost("GetSalesReport")]
        public async Task<ActionResult<IEnumerable<SalesOrPurchaseReportDto>>> GetSalesReport(SalesReportRequest request)
        {
            var data = await _reportService.GetSalesReportAsync(request.startDate,request.endDate,request.productId,request.categoryId);
            return Ok(data);
        }

        [HttpPost("GetPurchaseReport")]
        public async Task<ActionResult<IEnumerable<SalesOrPurchaseReportDto>>> GetPurchaseReport(SalesReportRequest request)
        {
            var data = await _reportService.GetPurchaseReportAsync(request.startDate, request.endDate, request.productId, request.categoryId);
            return Ok(data);
        }

        [HttpPost("GetInventoryReport")]
        public async Task<ActionResult<IEnumerable<InventoryReportDto>>> GetInventoryReport(SalesReportRequest request)
        {
            var data = await _reportService.GetInventoryReportAsync(request.startDate, request.endDate, request.productId, request.categoryId);
            return Ok(data);
        }

        [HttpPost("GetBalanceSheet")]
        public async Task<ActionResult<IEnumerable<BalanceSheetResult>>> GetBalanceSheet(BalanaceSheetRequest request)
        {
            var data = await _financialAccountService.GetBalanceSheetAsync(request.asOfDate);
            return Ok(data);
        }

        [HttpPost("GetCashFlow")]
        public async Task<ActionResult<IEnumerable<CashFlowReport>>> GetCashFlow(CashFlowRequest request)
        {
            var data = await _financialAccountService.GetCashFlowAsync(request.startDate,request.endDate);
            return Ok(data);
        }

        [HttpPost("GetProfitLoss")]
        public async Task<ActionResult<IEnumerable<ProfitLossReport>>> GetProfitLoss(CashFlowRequest request)
        {
            var data = await _financialAccountService.GetProfitLossAsync(request.startDate, request.endDate);
            return Ok(data);
        }

        [HttpPost("GetTrialBalance")]
        public async Task<ActionResult<IEnumerable<TrialBalanceReport>>> GetTrialBalance(CashFlowRequest request)
        {
            var data = await _financialAccountService.GetTrialBalanceAsync(request.startDate, request.endDate);
            return Ok(data);
        }

        [HttpGet("GetPayments")]
        public async Task<IActionResult> GetPayments([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate, [FromQuery] string? paymentType=null)
        {
            var result = await _financialAccountService.GetPaymentsAsync(startDate, endDate, paymentType);
            return Ok(result);
        }

        [HttpGet("stock-in-out")]
        public async Task<IActionResult> GetStockInOutReport(DateTime startDate, DateTime endDate)
        {
            var result = await _financialAccountService.GetStockInOutReport(startDate,endDate);

            return Ok(result);
        }
    }
}
