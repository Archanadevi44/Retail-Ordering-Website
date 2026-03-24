using RetailOrdering.API.DTOs.Review;
using RetailOrdering.API.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RetailOrdering.API.Services.Interfaces
{
    public interface IReviewService
    {
        Task<IEnumerable<Review>> GetReviewsByProductIdAsync(int productId);
        Task<Review> GetReviewByIdAsync(int id);
        Task AddReviewAsync(CreateReviewDTO dto);
        Task UpdateReviewAsync(int id, CreateReviewDTO dto);
        Task DeleteReviewAsync(int id);
    }
}