namespace RetailOrdering.MVC.Models.Product
{
    public class UpdateSeasonalOfferViewModel
    {
        public int ProductId { get; set; }

        public bool IsSeasonal { get; set; }

        public decimal? DiscountPercentage { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
