using RetailOrdering.MVC.Models.Cart;

namespace RetailOrdering.MVC.Models.Order
{
    public class CheckoutViewModel
    {
        public List<CartItemViewModel> Items { get; set; }

        public string CouponCode { get; set; }

        public decimal TotalAmount { get; set; }
    }
}
