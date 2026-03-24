using System;

namespace RetailOrdering.API.DTOs.Product
{
    public class UpdateSeasonalOfferDTO
    {
        public int ProductId { get; set; }

        public bool IsSeasonal { get; set; }

        public decimal? DiscountPercentage { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}