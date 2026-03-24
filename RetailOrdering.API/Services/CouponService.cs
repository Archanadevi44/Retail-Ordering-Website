using RetailOrdering.API.DTOs.Coupon;
using RetailOrdering.API.Models;
using RetailOrdering.API.Repositories.Interfaces;
using RetailOrdering.API.Services.Interfaces;

namespace RetailOrdering.API.Services
{
    public class CouponService : ICouponService
    {
        private readonly ICouponRepository _couponRepo;

        public CouponService(ICouponRepository couponRepo)
        {
            _couponRepo = couponRepo;
        }

        public async Task<(bool Success, string Message)> CreateCouponAsync(CreateCouponDTO dto)
        {
            var existing = await _couponRepo.GetByCodeAsync(dto.Code);

            if (existing != null)
                return (false, "Coupon already exists");

            var coupon = new Coupon
            {
                Code = dto.Code,
                DiscountAmount = dto.DiscountAmount,
                ExpiryDate = dto.ExpiryDate
            };

            await _couponRepo.AddAsync(coupon);

            return (true, "Coupon created successfully");
        }

        public async Task<Coupon> GetCouponByCodeAsync(string code)
        {
            return await _couponRepo.GetByCodeAsync(code);
        }
    }
}