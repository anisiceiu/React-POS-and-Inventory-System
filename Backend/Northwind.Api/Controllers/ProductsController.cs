using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Northwind.Application.Common;
using Northwind.Application.DTOs;
using Northwind.Application.Interfaces;

namespace Northwind.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: api/Product
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll()
        {
            var products = await _productService.GetAllWithIncludesAsync();
            return Ok(products);
        }

        // GET: api/Product/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetById(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        // POST: api/Product
        [HttpPost]
        public async Task<ActionResult<ProductDto>> Create(ProductDto productDto)
        {
            var created = await _productService.CreateAsync(productDto);
            return CreatedAtAction(nameof(GetById), new { id = created.ProductId }, created);
        }

        // PUT: api/Product/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ProductDto productDto)
        {
            if (id != productDto.ProductId) return BadRequest("Id mismatch");

            var updated = await _productService.UpdateAsync(productDto);
            if (!updated) return NotFound();

            return NoContent();
        }

        // DELETE: api/Product/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _productService.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }

        [HttpGet("GetInventoryList")]
        public async Task<ActionResult<IEnumerable<ProductForInventory>>> GetInventoryList(string? searchTerm=null)
        {
            var products = await _productService.GetInventoryListAsync(searchTerm);
            return Ok(products);
        }

        [HttpPost("AdjustStock")]
        public async Task<IActionResult> AdjustStock([FromBody] StockAdjustmentRequest request)
        {
            try
            {
                await _productService.AdjustStockAsync(request);
                return Ok(new { message = "Stock adjusted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("GetLowStockProductList")]
        public async Task<ActionResult<IEnumerable<ProductForInventory>>> GetLowStockProductList()
        {
            var products = await _productService.GetLowStockProductListAsync();
            return Ok(products);
        }

        [HttpGet("by-barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            if (string.IsNullOrEmpty(barcode))
                return BadRequest("Barcode is required");

            var product = await _productService.GetByBarcodeAsync(barcode);

            if (product == null)
                return NotFound();

            return Ok(product);
        }

    }
}
