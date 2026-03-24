using Microsoft.AspNetCore.Mvc;
using RetailOrdering.API.DTOs.Coupon;
using RetailOrdering.API.DTOs.Order;
using RetailOrdering.API.DTOs.Product;
using RetailOrdering.API.Services.Interfaces;

namespace RetailOrdering.API.Controllers
{
    [Route("api/admin")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        // =========================
        // 🔥 PRODUCT MANAGEMENT
        // =========================

        [HttpPost("product")]
        public async Task<IActionResult> AddProduct([FromBody] ProductCreateDTO dto)
        {
            try
            {
                if (dto == null)
                    return BadRequest("Request body cannot be null");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (string.IsNullOrWhiteSpace(dto.Name))
                    return BadRequest("Product name is required");

                if (dto.Price <= 0)
                    return BadRequest("Price must be greater than 0");

                if (dto.StockQuantity < 0)
                    return BadRequest("Stock cannot be negative");

                var result = await _adminService.AddProductAsync(dto);

                if (!result.Success)
                    return BadRequest(result.Message);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while adding product",
                    error = ex.Message
                });
            }
        }

        [HttpPut("product")]
        public async Task<IActionResult> UpdateProduct([FromBody] ProductUpdateDTO dto)
        {
            try
            {
                if (dto == null)
                    return BadRequest("Request body cannot be null");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (dto.Id <= 0)
                    return BadRequest("Invalid product ID");

                if (dto.Price <= 0)
                    return BadRequest("Price must be valid");

                var result = await _adminService.UpdateProductAsync(dto);

                if (!result.Success)
                    return NotFound(result.Message);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while updating product",
                    error = ex.Message
                });
            }
        }

        [HttpDelete("product/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest("Invalid product ID");

                var result = await _adminService.DeleteProductAsync(id);

                if (!result.Success)
                    return NotFound(result.Message);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while deleting product",
                    error = ex.Message
                });
            }
        }

        // =========================
        // 🔥 SEASONAL OFFER
        // =========================

        [HttpPut("product/seasonal")]
        public async Task<IActionResult> UpdateSeasonalOffer([FromBody] UpdateSeasonalOfferDTO dto)
        {
            try
            {
                if (dto == null)
                    return BadRequest("Request body cannot be null");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (dto.ProductId <= 0)
                    return BadRequest("Invalid product ID");

                if (dto.IsSeasonal)
                {
                    if (dto.DiscountPercentage == null ||
                        dto.DiscountPercentage <= 0 ||
                        dto.DiscountPercentage > 90)
                        return BadRequest("Discount must be between 1% and 90%");

                    if (dto.StartDate == null || dto.EndDate == null)
                        return BadRequest("Start and End dates are required");

                    if (dto.StartDate >= dto.EndDate)
                        return BadRequest("End date must be after start date");

                    if (dto.EndDate < DateTime.UtcNow)
                        return BadRequest("Offer cannot be in the past");
                }

                var result = await _adminService.UpdateSeasonalOfferAsync(dto);

                if (!result.Success)
                    return BadRequest(result.Message);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while updating seasonal offer",
                    error = ex.Message
                });
            }
        }

        // =========================
        // 🔥 ORDER MANAGEMENT
        // =========================

        [HttpGet("orders")]
        public async Task<IActionResult> GetOrders()
        {
            try
            {
                var orders = await _adminService.GetOrdersAsync();

                if (orders == null || !orders.Any())
                    return Ok(new List<OrderResponseDTO>());

                return Ok(orders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while fetching orders",
                    error = ex.Message
                });
            }
        }

        // =========================
        // 🔥 COUPON MANAGEMENT
        // =========================

        [HttpPost("coupon")]
        public async Task<IActionResult> CreateCoupon([FromBody] CreateCouponDTO dto)
        {
            try
            {
                if (dto == null)
                    return BadRequest("Request body cannot be null");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (string.IsNullOrWhiteSpace(dto.Code))
                    return BadRequest("Coupon code is required");

                if (dto.DiscountAmount <= 0)
                    return BadRequest("Discount must be greater than 0");

                if (dto.ExpiryDate < DateTime.UtcNow)
                    return BadRequest("Expiry date cannot be in the past");

                var result = await _adminService.CreateCouponAsync(dto);

                if (!result.Success)
                    return BadRequest(result.Message);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while creating coupon",
                    error = ex.Message
                });
            }
        }
    }
}