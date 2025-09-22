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
    public class PurchasesController : ControllerBase
    {
        private readonly IPurchaseService _purchasesService;

        public PurchasesController(IPurchaseService purchasesService)
        {
            _purchasesService = purchasesService;
        }

        [HttpGet("PurchaseDetailsById/{purchaseId}")]
        public async Task<ActionResult<InvoiceResponse>> PurchaseDetailsById(int purchaseId)
        {
            var sale = await _purchasesService.GetInvoiceByPurchaseIdAsync(purchaseId);
            return Ok(sale);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PurchaseDto>>> GetAll()
        {
            var purchases = await _purchasesService.GetAllAsync();
            return Ok(purchases);
        }

        [HttpPost("SearchPurchases")]
        public async Task<ActionResult> SearchPurchases([FromBody] SearchPurchasesRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var purchases = await _purchasesService.SearchPurchasesAsync(request.supplierName, request.supplierPhone, request.invoiceNumber);

                return Ok(purchases);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An unexpected error occurred while processing the sale.");
            }
        }

        [HttpPost("ProcessPurchase")]
        public async Task<ActionResult> ProcessPurchase([FromBody] ProcessPurchaseRequest request)
        {
            // 1. Basic Model Validation
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var transactionId = await _purchasesService.ProcessPurchaseAsync(
                    request.Purchase,
                    request.PurchaseDetails,
                    request.Payment
                );
                // 3. Return success response with result
                return Ok(transactionId);
            }
            catch (ArgumentException argEx)
            {
                return BadRequest(argEx.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An unexpected error occurred while processing the purchase.");
            }
        }

        [HttpPost("ProcessPurchaseReturn")]
        public async Task<ActionResult> ProcessPurchaseReturn([FromBody] ProcessPurchaseReturnRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _purchasesService.ProcessPurchaseReturnAsync(request.purchaseId,request.returnedItems,request.reason,request.processedBy,request!.payment!.paymentType,request.tax,request.accountId,request.issueRefund);
                return Ok("Return processed successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An unexpected error occurred while processing the Return.");
            }
        }
    }
}
