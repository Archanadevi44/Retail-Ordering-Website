using RetailOrdering.API.Models;

namespace RetailOrdering.API.Repositories.Interfaces
{
    public interface ICouponRepository
    {
        Task<Coupon> GetByCodeAsync(string code);
        Task AddAsync(Coupon coupon);
    }
}