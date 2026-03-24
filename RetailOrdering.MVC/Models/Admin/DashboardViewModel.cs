using RetailOrdering.MVC.Models.Product;
using RetailOrdering.MVC.Models.Order;
using RetailOrdering.MVC.Models.Coupon;
using RetailOrdering.MVC.Models.Review;
using System.Collections.Generic;

namespace RetailOrdering.MVC.Models.Admin
{
    public class DashboardViewModel
    {
        // Summary Stats
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }

        // Lists
        public List<ProductViewModel> Products { get; set; } = new();
        public List<OrderViewModel> Orders { get; set; } = new();
        public List<CreateCouponViewModel> Coupons { get; set; } = new();
        public List<ReviewViewModel> Reviews { get; set; } = new();
        public List<UpdateSeasonalOfferViewModel> SeasonalOffers { get; set; } = new();
    }
}