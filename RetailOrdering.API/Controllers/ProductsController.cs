using Microsoft.AspNetCore.Mvc;
using RetailOrdering.API.Models;
using RetailOrdering.API.Services.Interfaces;

namespace RetailOrdering.API.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        // =========================
        // 🔥 GET ALL PRODUCTS
        // =========================
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                var products = await _productService.GetAllProductsAsync();

                if (products == null || !products.Any())
                    return Ok(new List<Product>());

                return Ok(products);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error fetching products",
                    error = ex.Message
                });
            }
        }

        // =========================
        // 🔥 GET PRODUCT BY ID
        // =========================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest("Invalid product ID");

                var product = await _productService.GetProductByIdAsync(id);

                if (product == null)
                    return NotFound("Product not found");

                return Ok(product);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error fetching product",
                    error = ex.Message
                });
            }
        }
    }
}