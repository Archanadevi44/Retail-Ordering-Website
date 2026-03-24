using RetailOrdering.API.DTOs.Product;
using RetailOrdering.API.DTOs.Order;
using RetailOrdering.API.DTOs.Coupon;

namespace RetailOrdering.API.Services.Interfaces
{
    public interface IAdminService
    {
        // Product
        Task<(bool Success, string Message)> AddProductAsync(ProductCreateDTO dto);
        Task<(bool Success, string Message)> UpdateProductAsync(ProductUpdateDTO dto);
        Task<(bool Success, string Message)> DeleteProductAsync(int productId);

        // Orders
        Task<IEnumerable<OrderResponseDTO>> GetOrdersAsync();

        // Coupon
        Task<(bool Success, string Message)> CreateCouponAsync(CreateCouponDTO dto);

        // Seasonal
        Task<(bool Success, string Message)> UpdateSeasonalOfferAsync(UpdateSeasonalOfferDTO dto);
    }
}