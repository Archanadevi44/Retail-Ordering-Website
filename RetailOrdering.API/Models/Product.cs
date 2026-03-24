namespace RetailOrdering.API.Models
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public int BrandId { get; set; }
        public Brand Brand { get; set; }

        public int StockQuantity { get; set; }
        public string ImageUrl { get; set; }

        public bool IsSeasonal { get; set; }
        public decimal? SeasonalDiscountPercentage { get; set; }

        public DateTime? OfferStartDate { get; set; }
        public DateTime? OfferEndDate { get; set; }
        public ICollection<Review> Reviews { get; set; }
    }
}
