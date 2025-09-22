using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Northwind.Application.DTOs;
using Northwind.Application.Interfaces;

namespace Northwind.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FiscalYearsController : ControllerBase
    {
        private readonly IFiscalYearService _fiscalYearService;

        public FiscalYearsController(IFiscalYearService fiscalYearService)
        {
            _fiscalYearService = fiscalYearService;
        }

        // GET: api/FiscalYears
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FiscalYearDto>>> GetAll()
        {
            var fiscalYears = await _fiscalYearService.GetAllAsync();
            return Ok(fiscalYears);
        }

        // GET: api/FiscalYears/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FiscalYearDto>> GetById(int id)
        {
            var fiscalYear = await _fiscalYearService.GetByIdAsync(id);
            if (fiscalYear == null) return NotFound();
            return Ok(fiscalYear);
        }

        // POST: api/FiscalYears
        [HttpPost]
        public async Task<ActionResult<FiscalYearDto>> Create(FiscalYearDto fiscalYearDto)
        {
            var created = await _fiscalYearService.CreateAsync(fiscalYearDto);
            return CreatedAtAction(nameof(GetById), new { id = created.FiscalYearId }, created);
        }

        // PUT: api/FiscalYears/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, FiscalYearDto fiscalYearDto)
        {
            if (id != fiscalYearDto.FiscalYearId) return BadRequest("Id mismatch");

            var updated = await _fiscalYearService.UpdateAsync(fiscalYearDto);
            if (!updated) return NotFound();

            return NoContent();
        }

        // DELETE: api/FiscalYears/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _fiscalYearService.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
