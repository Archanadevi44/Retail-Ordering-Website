using RetailOrdering.API.DTOs.Coupon;
using RetailOrdering.API.Models;

namespace RetailOrdering.API.Services.Interfaces
{
    public interface ICouponService
    {
        Task<(bool Success, string Message)> CreateCouponAsync(CreateCouponDTO dto);
        Task<Coupon> GetCouponByCodeAsync(string code);
    }
}