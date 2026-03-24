using RetailOrdering.API.Models;
using System.Threading.Tasks;

namespace RetailOrdering.API.Repositories.Interfaces
{
    public interface ICartRepository
    {
        Task<Cart?> GetUserCartAsync(int userId);
        Task<CartItem?> GetCartItemByIdAsync(int cartItemId);
        Task AddAsync(Cart cart);
        void Update(Cart cart);
        void UpdateCartItem(CartItem cartItem);
        Task<bool> SaveAsync();
    }
}