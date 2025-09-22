using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Northwind.Application.Common;
using Northwind.Application.DTOs;
using Northwind.Application.Interfaces;
using Northwind.Application.Services;

namespace Northwind.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SalesController : ControllerBase
    {
        private readonly ISalesService _salesService;

        public SalesController(ISalesService salesService)
        {
            _salesService = salesService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SaleDto>>> GetAll()
        {
            var sales = await _salesService.GetAllAsync();
            return Ok(sales);
        }

        [HttpGet("SaleDetailsById/{saleId}")]
        public async Task<ActionResult<InvoiceResponse>> GetSaleDetailsById(int saleId)
        {
            var sale = await _salesService.GetInvoiceBySaleIdAsync(saleId);
            return Ok(sale);
        }

        [HttpPost("SearchSales")]
        public async Task<ActionResult> SearchSales([FromBody] SearchSalesRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var sales = await _salesService.SearchSalesAsync( request.customerName,request.customerPhone,request.invoiceNumber);

                return Ok(sales);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An unexpected error occurred while processing the sale.");
            }
        }

        [HttpPost("ProcessSale")]
        public async Task<ActionResult> ProcessSale([FromBody] ProcessSaleRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var transactionId = await _salesService.ProcessSaleAsync(
                   request.Sale,
                   request.SaleDetails,
                   request.Payment
               );

                return Ok(transactionId);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An unexpected error occurred while processing the sale.");
            }
        }


        [HttpPost("ProcessSaleReturn")]
        public async Task<ActionResult> ProcessSaleReturn([FromBody] ProcessSaleReturnRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _salesService.ProcessSaleReturnAsync(request.SaleId, request.ReturnedItems, request.Reason, request.ProcessedBy,request.tax, request.accountId, request.IssueRefund);

                return Ok("Return processed successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An unexpected error occurred while processing the Return.");
            }
        }
    }
}
