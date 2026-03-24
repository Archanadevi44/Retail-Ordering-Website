namespace RetailOrdering.API.DTOs.Product
{
    public class ProductResponseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string CategoryName { get; set; }
        public string BrandName { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }
}
