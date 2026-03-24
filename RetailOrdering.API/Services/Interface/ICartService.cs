using RetailOrdering.API.DTOs.Cart;
using System.Threading.Tasks;

namespace RetailOrdering.API.Services.Interface
{
    public interface ICartService
    {
        Task<CartResponseDTO> GetCartByUserAsync(int userId);
        Task<CartResponseDTO> AddToCartAsync(AddToCartDTO dto);
        Task<CartResponseDTO> UpdateCartAsync(UpdateCartDTO dto);
    }
}