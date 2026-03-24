namespace RetailOrdering.API.DTOs.Cart
{
    public class AddToCartDTO
    {
        public int UserId { get; set; }   // 🔥 Important
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
