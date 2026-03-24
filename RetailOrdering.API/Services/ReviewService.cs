using RetailOrdering.API.DTOs.Review;
using RetailOrdering.API.Models;
using RetailOrdering.API.Repositories.Interfaces;
using RetailOrdering.API.Services.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RetailOrdering.API.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepo;

        public ReviewService(IReviewRepository reviewRepo)
        {
            _reviewRepo = reviewRepo;
        }

        public async Task AddReviewAsync(CreateReviewDTO dto)
        {
            var review = new Review
            {
                UserId = dto.UserId,
                ProductId = dto.ProductId,
                Rating = dto.Rating,
                Comment = dto.Comment
            };

            await _reviewRepo.AddReviewAsync(review);
        }

        public async Task DeleteReviewAsync(int id)
        {
            await _reviewRepo.DeleteReviewAsync(id);
        }

        public async Task<Review> GetReviewByIdAsync(int id)
        {
            return await _reviewRepo.GetReviewByIdAsync(id);
        }

        public async Task<IEnumerable<Review>> GetReviewsByProductIdAsync(int productId)
        {
            return await _reviewRepo.GetReviewsByProductIdAsync(productId);
        }

        public async Task UpdateReviewAsync(int id, CreateReviewDTO dto)
        {
            var review = await _reviewRepo.GetReviewByIdAsync(id);
            if (review != null)
            {
                review.Rating = dto.Rating;
                review.Comment = dto.Comment;
                await _reviewRepo.UpdateReviewAsync(review);
            }
        }
    }
}