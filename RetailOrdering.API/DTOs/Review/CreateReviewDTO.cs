namespace RetailOrdering.API.DTOs.Review
{
    public class CreateReviewDTO
    {
        public int UserId { get; set; }
        public int ProductId { get; set; }

        public int Rating { get; set; } // 1 to 5
        public string Comment { get; set; }
    }
}
