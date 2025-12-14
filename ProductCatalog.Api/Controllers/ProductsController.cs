using Microsoft.AspNetCore.Mvc;
using ProductCatalog.Application.Services;
using Production_Grade_C__Web_API.ProductCatalog.Api.DTOs;

namespace Production_Grade_C__Web_API.ProductCatalog.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _productService;

        public ProductsController(ProductService productService)
        {
            _productService = productService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] ProductDto dto)
        {
            var id = await _productService.CreateProductAsync(dto.Name, dto.SkuCode, dto.Price, dto.Currency, dto.CategoryId);
            return Ok(new { ProductId = id });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(Guid id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productService.GetAllProductsAsync();
            return Ok(products);
        }
    }
}
