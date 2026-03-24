namespace RetailOrdering.MVC.Models.Review
{
    public class CreateReviewViewModel
    {
        public int ProductId { get; set; }

        public int Rating { get; set; }
        public string Comment { get; set; }
    }
}
