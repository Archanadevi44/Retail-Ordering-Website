namespace RetailOrdering.MVC.Models.Order
{
    public class OrderViewModel
    {
        public int OrderId { get; set; }

        public DateTime CreatedAt { get; set; }
        public string Status { get; set; }

        public decimal TotalAmount { get; set; }

        public List<OrderItemViewModel> Items { get; set; }
    }
}
