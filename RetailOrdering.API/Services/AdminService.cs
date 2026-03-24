using RetailOrdering.API.DTOs.Product;
using RetailOrdering.API.DTOs.Order;
using RetailOrdering.API.DTOs.Coupon;
using RetailOrdering.API.Models;
using RetailOrdering.API.Repositories.Interfaces;
using RetailOrdering.API.Services.Interfaces;

namespace RetailOrdering.API.Services
{
    public class AdminService : IAdminService
    {
        private readonly IProductRepository _productRepo;
        private readonly IOrderRepository _orderRepo;
        private readonly ICouponRepository _couponRepo;

        public AdminService(
            IProductRepository productRepo,
            IOrderRepository orderRepo,
            ICouponRepository couponRepo)
        {
            _productRepo = productRepo;
            _orderRepo = orderRepo;
            _couponRepo = couponRepo;
        }

        // =========================
        // PRODUCT
        // =========================

        public async Task<(bool Success, string Message)> AddProductAsync(ProductCreateDTO dto)
        {
            var existing = await _productRepo.GetByNameAsync(dto.Name);
            if (existing != null)
                return (false, "Product already exists");

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                CategoryId = dto.CategoryId,
                BrandId = dto.BrandId,
                ImageUrl = dto.ImageUrl
            };

            await _productRepo.AddAsync(product);
            return (true, "Product added successfully");
        }

        public async Task<(bool Success, string Message)> UpdateProductAsync(ProductUpdateDTO dto)
        {
            var product = await _productRepo.GetByIdAsync(dto.Id);
            if (product == null)
                return (false, "Product not found");

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
            product.CategoryId = dto.CategoryId;
            product.BrandId = dto.BrandId;
            product.ImageUrl = dto.ImageUrl;

            await _productRepo.UpdateAsync(product);
            return (true, "Product updated successfully");
        }

        public async Task<(bool Success, string Message)> DeleteProductAsync(int productId)
        {
            var product = await _productRepo.GetByIdAsync(productId);
            if (product == null)
                return (false, "Product not found");

            await _productRepo.DeleteAsync(productId);
            return (true, "Product deleted successfully");
        }

        // =========================
        // ORDERS
        // =========================

        public async Task<IEnumerable<OrderResponseDTO>> GetOrdersAsync()
        {
            var orders = await _orderRepo.GetAllAsync();

            return orders.Select(o => new OrderResponseDTO
            {
                OrderId = o.Id, // ✅ FIXED

                TotalAmount = o.TotalAmount,
                Status = o.Status,
                CreatedAt = o.CreatedAt,

                Items = o.Items.Select(i => new OrderItemResponseDTO
                {
                    ProductName = i.Product?.Name, // ✅ FIXED
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            });
        }

        // =========================
        // COUPON
        // =========================

        public async Task<(bool Success, string Message)> CreateCouponAsync(CreateCouponDTO dto)
        {
            var existing = await _couponRepo.GetByCodeAsync(dto.Code);
            if (existing != null)
                return (false, "Coupon already exists");

            var coupon = new Coupon
            {
                Code = dto.Code,
                DiscountAmount = dto.DiscountAmount,
                ExpiryDate = dto.ExpiryDate
            };

            await _couponRepo.AddAsync(coupon);
            return (true, "Coupon created successfully");
        }

        // =========================
        // SEASONAL OFFER
        // =========================

        public async Task<(bool Success, string Message)> UpdateSeasonalOfferAsync(UpdateSeasonalOfferDTO dto)
        {
            var product = await _productRepo.GetByIdAsync(dto.ProductId);
            if (product == null)
                return (false, "Product not found");

            if (dto.IsSeasonal)
            {
                product.IsSeasonal = true;
                product.SeasonalDiscountPercentage = dto.DiscountPercentage;
                product.OfferStartDate = dto.StartDate;
                product.OfferEndDate = dto.EndDate;
            }
            else
            {
                product.IsSeasonal = false;
                product.SeasonalDiscountPercentage = null;
                product.OfferStartDate = null;
                product.OfferEndDate = null;
            }

            await _productRepo.UpdateAsync(product);
            return (true, "Seasonal offer updated successfully");
        }
    }
}