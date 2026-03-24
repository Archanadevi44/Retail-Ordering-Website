namespace RetailOrdering.MVC.Models.Cart
{
    public class CartViewModel
    {
        public int CartId { get; set; }

        public List<CartItemViewModel> Items { get; set; }

        public decimal TotalAmount
        {
            get
            {
                return Items?.Sum(i => i.Total) ?? 0;
            }
        }
    }
}
