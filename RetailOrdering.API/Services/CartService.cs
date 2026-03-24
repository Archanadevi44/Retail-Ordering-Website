using RetailOrdering.API.DTOs.Cart;
using RetailOrdering.API.Models;
using RetailOrdering.API.Repositories.Interfaces;
using RetailOrdering.API.Services.Interface;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RetailOrdering.API.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepo;
        private readonly IProductRepository _productRepo;

        public CartService(ICartRepository cartRepo, IProductRepository productRepo)
        {
            _cartRepo = cartRepo;
            _productRepo = productRepo;
        }

        public async Task<CartResponseDTO> GetCartByUserAsync(int userId)
        {
            var cart = await _cartRepo.GetUserCartAsync(userId);
            if (cart == null) return null;

            var totalAmount = cart.Items.Sum(ci => ci.Quantity * ci.Product.Price);

            return new CartResponseDTO
            {
                CartId = cart.Id,
                TotalAmount = totalAmount,
                Items = cart.Items.Select(ci => new CartItemResponseDTO
                {
                    ProductId = ci.ProductId,
                    ProductName = ci.Product.Name,
                    Quantity = ci.Quantity,
                    Price = ci.Product.Price
                }).ToList()
            };
        }

        public async Task<CartResponseDTO> AddToCartAsync(AddToCartDTO dto)
        {
            var cart = await _cartRepo.GetUserCartAsync(dto.UserId);
            if (cart == null)
            {
                cart = new Cart { UserId = dto.UserId };
                await _cartRepo.AddAsync(cart);
            }

            var cartItem = cart.Items.FirstOrDefault(ci => ci.ProductId == dto.ProductId);
            if (cartItem != null)
            {
                cartItem.Quantity += dto.Quantity;
            }
            else
            {
                var product = await _productRepo.GetByIdAsync(dto.ProductId);
                if (product == null) throw new Exception("Product not found");

                cartItem = new CartItem
                {
                    Cart = cart,
                    Product = product,
                    ProductId = product.Id,
                    Quantity = dto.Quantity
                };
                cart.Items.Add(cartItem);
            }

            _cartRepo.Update(cart);
            await _cartRepo.SaveAsync();

            return await GetCartByUserAsync(dto.UserId);
        }

        public async Task<CartResponseDTO> UpdateCartAsync(UpdateCartDTO dto)
        {
            var cartItem = await _cartRepo.GetCartItemByIdAsync(dto.CartItemId);
            if (cartItem == null) throw new Exception("Cart item not found");

            cartItem.Quantity = dto.Quantity;
            _cartRepo.UpdateCartItem(cartItem);
            await _cartRepo.SaveAsync();

            return await GetCartByUserAsync(cartItem.Cart.UserId);
        }
    }
}