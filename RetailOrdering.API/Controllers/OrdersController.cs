using Microsoft.AspNetCore.Mvc;
using RetailOrdering.API.DTOs.Order;
using RetailOrdering.API.Services.Interfaces;

namespace RetailOrdering.API.Controllers
{
    [Route("api/orders")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // =========================
        // 🔥 PLACE ORDER
        // =========================
        [HttpPost]
        public async Task<IActionResult> PlaceOrder([FromBody] CreateOrderDTO dto)
        {
            try
            {
                if (dto == null)
                    return BadRequest("Request body cannot be null");

                var result = await _orderService.PlaceOrderAsync(dto);

                if (!result.Success)
                    return BadRequest(result.Message);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error placing order",
                    error = ex.Message
                });
            }
        }

        // =========================
        // 🔥 GET ALL ORDERS
        // =========================
        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            try
            {
                var orders = await _orderService.GetOrdersAsync();
                return Ok(orders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error fetching orders",
                    error = ex.Message
                });
            }
        }

        // =========================
        // 🔥 GET ORDER BY ID
        // =========================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest("Invalid ID");

                var order = await _orderService.GetOrderByIdAsync(id);

                if (order == null)
                    return NotFound("Order not found");

                return Ok(order);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error fetching order",
                    error = ex.Message
                });
            }
        }
    }
}