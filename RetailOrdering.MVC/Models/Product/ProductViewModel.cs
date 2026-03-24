namespace RetailOrdering.MVC.Models.Product
{
    public class ProductViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }

        public decimal Price { get; set; }

        public string CategoryName { get; set; }
        public string BrandName { get; set; }

        public int StockQuantity { get; set; }
        public string ImageUrl { get; set; }
        public bool IsSeasonal { get; set; }

        public decimal? SeasonalDiscountPercentage { get; set; }

        public DateTime? OfferStartDate { get; set; }
        public DateTime? OfferEndDate { get; set; }

        public decimal FinalPrice { get; set; }
        public bool IsOfferActive { get; set; }
    }
}
