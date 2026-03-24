using Microsoft.AspNetCore.Mvc;
using RetailOrdering.API.DTOs.Coupon;
using RetailOrdering.API.Services.Interfaces;

namespace RetailOrdering.API.Controllers
{
    [Route("api/coupons")]
    [ApiController]
    public class CouponController : ControllerBase
    {
        private readonly ICouponService _couponService;

        public CouponController(ICouponService couponService)
        {
            _couponService = couponService;
        }

        // =========================
        // 🔥 CREATE COUPON
        // =========================
        [HttpPost]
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

                var result = await _couponService.CreateCouponAsync(dto);

                if (!result.Success)
                    return BadRequest(result.Message);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error creating coupon",
                    error = ex.Message
                });
            }
        }

        // =========================
        // 🔥 GET COUPON BY CODE
        // =========================
        [HttpGet("{code}")]
        public async Task<IActionResult> GetCoupon(string code)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(code))
                    return BadRequest("Coupon code is required");

                var coupon = await _couponService.GetCouponByCodeAsync(code);

                if (coupon == null)
                    return NotFound("Coupon not found");

                return Ok(coupon);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error fetching coupon",
                    error = ex.Message
                });
            }
        }
    }
}