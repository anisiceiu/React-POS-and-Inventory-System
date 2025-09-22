using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Northwind.Application.Common;
using Northwind.Application.DTOs;
using Northwind.Application.Interfaces;
using Northwind.Application.Services;
using Northwind.Core.Entities;

namespace Northwind.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FinancialAccountController : ControllerBase
    {
        private readonly IFinancialAccountService _financialAccountService;

        public FinancialAccountController(IFinancialAccountService financialAccountService)
        {
            _financialAccountService = financialAccountService;
        }

        // GET: api/Category
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FinancialAccountDto>>> GetAll()
        {
            var categories = await _financialAccountService.GetAllAsync();
            return Ok(categories);
        }

        // GET: api/Category/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FinancialAccountDto>> GetById(int id)
        {
            var category = await _financialAccountService.GetByIdAsync(id);
            if (category == null) return NotFound();
            return Ok(category);
        }

        // POST: api/Category
        [HttpPost]
        public async Task<ActionResult<FinancialAccountDto>> Create(FinancialAccountDto financialAccountDto)
        {
            var created = await _financialAccountService.CreateAsync(financialAccountDto);
            return CreatedAtAction(nameof(GetById), new { id = created.AccountId }, created);
        }

        // PUT: api/Category/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, FinancialAccountDto financialAccountDto)
        {
            if (id != financialAccountDto.AccountId) return BadRequest("Id mismatch");

            var updated = await _financialAccountService.UpdateAsync(financialAccountDto);
            if (!updated) return NotFound();

            return NoContent();
        }

        // DELETE: api/Category/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _financialAccountService.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }

        [HttpGet("GetAllCashOrBankAccounts")]
        public async Task<ActionResult<FinancialAccountDto>> GetAllCashOrBankAccounts()
        {
            var accounts = await _financialAccountService.GetAllCashOrBankAccountsAsync();
            if (accounts == null) return NotFound();
            return Ok(accounts);
        }

        [HttpGet("GetAllPaymentAccounts")]
        public async Task<ActionResult<FinancialAccountDto>> GetAllPaymentAccounts()
        {
            var accounts = await _financialAccountService.GetAllPaymentAccountsAsync();
            if (accounts == null) return NotFound();
            return Ok(accounts);
        }

        [HttpPost("AddPayment")]
        public async Task<ActionResult<FinancialAccountDto>> AddPayment(PaymentDto payment)
        {
            var result = await _financialAccountService.AddPaymentAsync(payment);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("GetSalesSummary")]
        public async Task<ActionResult<SalesSummaryDto>> GetSalesSummary()
        {
            var result = await _financialAccountService.GetSalesSummary();
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("GetMonthlyRevenue/{year}")]
        public async Task<IActionResult> GetMonthlyRevenue(int year)
        {
            var result = await _financialAccountService.GetMonthlyRevenueAsync(year);
            return Ok(result);
        }

        [HttpGet("GetSalesByCategory")]
        public async Task<IActionResult> GetSalesByCategory([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            var result = await _financialAccountService.GetSalesByCategoryAsync(startDate, endDate);
            return Ok(result);
        }

        [HttpPost("cash-transfer")]
        public async Task<IActionResult> CashTransfer([FromBody] CashTransferDto dto)
        {
            if (dto.SourceAccountId == dto.DestinationAccountId)
            {
                return BadRequest("Source and destination accounts must be different.");
            }
            if (dto.Amount <= 0)
            {
                return BadRequest("Transfer amount must be greater than zero.");
            }
            try
            {
                var result = await _financialAccountService.CashTransfer(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                // Log the exception (not shown here for brevity)
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("SaveOpeningBalances")]
        public async Task<IActionResult> SaveOpeningBalances([FromBody] OpeningBalanceRequest request)
        {
           await _financialAccountService.AddOpeningBalanceAsync(
                request.CashAmount,
                request.BankAmount,
                request.StockItems
            );

            return Ok("Success");
        }

    }
}
