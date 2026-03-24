using RetailOrdering.API.DTOs.Order;

namespace RetailOrdering.API.Services.Interfaces
{
    public interface IOrderService
    {
        Task<(bool Success, string Message)> PlaceOrderAsync(CreateOrderDTO dto);
        Task<IEnumerable<OrderResponseDTO>> GetOrdersAsync();
        Task<OrderResponseDTO> GetOrderByIdAsync(int id);
    }
}