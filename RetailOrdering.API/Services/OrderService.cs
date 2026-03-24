using RetailOrdering.API.DTOs.Order;
using RetailOrdering.API.Models;
using RetailOrdering.API.Repositories.Interfaces;
using RetailOrdering.API.Services.Interfaces;

namespace RetailOrdering.API.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IProductRepository _productRepo;

        public OrderService(IOrderRepository orderRepo, IProductRepository productRepo)
        {
            _orderRepo = orderRepo;
            _productRepo = productRepo;
        }

        public async Task<(bool Success, string Message)> PlaceOrderAsync(CreateOrderDTO dto)
        {
            if (dto.Items == null || !dto.Items.Any())
                return (false, "Order must contain items");

            decimal totalAmount = 0;
            var orderItems = new List<OrderItem>();

            foreach (var item in dto.Items)
            {
                var product = await _productRepo.GetByIdAsync(item.ProductId);

                if (product == null)
                    return (false, $"Product with ID {item.ProductId} not found");

                if (product.StockQuantity < item.Quantity)
                    return (false, $"Insufficient stock for {product.Name}");

                product.StockQuantity -= item.Quantity;

                var orderItem = new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    Price = product.Price
                };

                totalAmount += product.Price * item.Quantity;
                orderItems.Add(orderItem);
            }

            var order = new Order
            {
                UserId = dto.UserId,   // 🔥 THIS IS MISSING
                CreatedAt = DateTime.UtcNow,
                Status = "Placed",
                TotalAmount = totalAmount,
                Items = orderItems
            };

            await _orderRepo.AddAsync(order);

            return (true, "Order placed successfully");
        }

        public async Task<IEnumerable<OrderResponseDTO>> GetOrdersAsync()
        {
            var orders = await _orderRepo.GetAllAsync();

            return orders.Select(o => new OrderResponseDTO
            {
                OrderId = o.Id,
                TotalAmount = o.TotalAmount,
                Status = o.Status,
                CreatedAt = o.CreatedAt,
                Items = o.Items.Select(i => new OrderItemResponseDTO
                {
                    ProductName = i.Product?.Name,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            });
        }

        public async Task<OrderResponseDTO> GetOrderByIdAsync(int id)
        {
            var order = await _orderRepo.GetByIdAsync(id);

            if (order == null)
                return null;

            return new OrderResponseDTO
            {
                OrderId = order.Id,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                CreatedAt = order.CreatedAt,
                Items = order.Items.Select(i => new OrderItemResponseDTO
                {
                    ProductName = i.Product?.Name,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            };
        }
    }
}