namespace RetailOrdering.MVC.Models.Coupon
{
    public class CreateCouponViewModel
    {
        public string Code { get; set; }
        public decimal DiscountAmount { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}
