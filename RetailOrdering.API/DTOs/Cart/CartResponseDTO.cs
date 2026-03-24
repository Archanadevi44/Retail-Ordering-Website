namespace RetailOrdering.API.DTOs.Cart
{
    public class CartResponseDTO
    {
        public int CartId { get; set; }
        public List<CartItemResponseDTO> Items { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class CartItemResponseDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
