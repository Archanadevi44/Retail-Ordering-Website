namespace RetailOrdering.API.DTOs.Order
{
    public class CreateOrderDTO
    {
        public int UserId { get; set; }
        public List<OrderItemDTO> Items { get; set; }
    }
}
