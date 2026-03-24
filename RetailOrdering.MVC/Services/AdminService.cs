using RetailOrdering.MVC.Models.Admin;
using RetailOrdering.MVC.Models.Coupon;
using RetailOrdering.MVC.Models.Order;
using RetailOrdering.MVC.Models.Product;
using RetailOrdering.MVC.Models.Review;
using RetailOrdering.MVC.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RetailOrdering.MVC.Services
{
    public class AdminService
    {
        private readonly IApiService _api;

        public AdminService(IApiService api)
        {
            _api = api;
        }

        // ================== DASHBOARD ==================
        public async Task<DashboardViewModel> GetDashboardAsync()
        {
            var products = await _api.GetAsync<List<ProductViewModel>>("api/products");
            var orders = await _api.GetAsync<List<OrderViewModel>>("api/orders");
            var coupons = await _api.GetAsync<List<CreateCouponViewModel>>("api/coupon");
            var seasonalOffers = await _api.GetAsync<List<UpdateSeasonalOfferViewModel>>("admin/product/seasonal");
            var reviews = await _api.GetAsync<List<ReviewViewModel>>("reviews");

            return new DashboardViewModel
            {
                Products = products ?? new List<ProductViewModel>(),
                Orders = orders ?? new List<OrderViewModel>(),
                Coupons = coupons ?? new List<CreateCouponViewModel>(),
                SeasonalOffers = seasonalOffers ?? new List<UpdateSeasonalOfferViewModel>(),
                Reviews = reviews ?? new List<ReviewViewModel>(),
                TotalOrders = orders?.Count ?? 0,
                TotalRevenue = orders?.Sum(o => o.TotalAmount) ?? 0
            };
        }

        // ================== PRODUCTS ==================
        public async Task<bool> CreateProductAsync(ProductViewModel model) =>
            await _api.PostAsync("api/admin/product", model);

        public async Task<bool> UpdateProductAsync(int productId, ProductViewModel model) =>
            await _api.PutAsync($"api/admin/product/{productId}", model);

        public async Task<bool> DeleteProductAsync(int productId) =>
            await _api.DeleteAsync($"api/admin/product/{productId}");

        public async Task<List<ProductViewModel>> GetAllProductsAsync() =>
            await _api.GetAsync<List<ProductViewModel>>("api/products") ?? new List<ProductViewModel>();

        // ================== COUPONS ==================
        public async Task<bool> CreateCouponAsync(CreateCouponViewModel model) =>
            await _api.PostAsync("api/coupon", model);

        public async Task<bool> UpdateCouponAsync(int couponId, CreateCouponViewModel model) =>
            await _api.PutAsync($"api/coupon/{couponId}", model);

        public async Task<bool> DeleteCouponAsync(int couponId) =>
            await _api.DeleteAsync($"api/coupon/{couponId}");

        public async Task<List<CreateCouponViewModel>> GetAllCouponsAsync() =>
            await _api.GetAsync<List<CreateCouponViewModel>>("api/coupon") ?? new List<CreateCouponViewModel>();

        // ================== SEASONAL OFFERS ==================
        public async Task<bool> CreateSeasonalOfferAsync(UpdateSeasonalOfferViewModel model) =>
            await _api.PostAsync("admin/product/seasonal", model);

        public async Task<bool> UpdateSeasonalOfferAsync(int offerId, UpdateSeasonalOfferViewModel model) =>
            await _api.PutAsync($"admin/product/seasonal/{offerId}", model);

        public async Task<bool> DeleteSeasonalOfferAsync(int offerId) =>
            await _api.DeleteAsync($"admin/product/seasonal/{offerId}");

        public async Task<List<UpdateSeasonalOfferViewModel>> GetAllSeasonalOffersAsync() =>
            await _api.GetAsync<List<UpdateSeasonalOfferViewModel>>("admin/product/seasonal") ?? new List<UpdateSeasonalOfferViewModel>();

        // ================== ORDERS ==================
        public async Task<List<OrderViewModel>> GetAllOrdersAsync() =>
            await _api.GetAsync<List<OrderViewModel>>("admin/orders") ?? new List<OrderViewModel>();
    }
}