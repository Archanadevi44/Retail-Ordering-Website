namespace RetailOrdering.MVC.Models.Product
{
    public class ProductFilterViewModel
    {
        public int? CategoryId { get; set; }
        public int? BrandId { get; set; }  // ✅ Brand filter

        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        public string SearchTerm { get; set; }
    }
}
