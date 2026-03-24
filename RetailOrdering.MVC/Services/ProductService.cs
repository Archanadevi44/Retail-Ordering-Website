using RetailOrdering.MVC.Models.Product;
using RetailOrdering.MVC.Services.Interfaces;
using RetailOrdering.API.DTOs.Product;

namespace RetailOrdering.MVC.Services
{
    public class ProductService
    {
        private readonly IApiService _api;

        public ProductService(IApiService api)
        {
            _api = api;
        }

        public async Task<List<ProductViewModel>> GetAllAsync(ProductFilterViewModel filter)
        {
            var products = await _api.GetAsync<List<ProductResponseDTO>>("api/admin/products");

            return products?.Select(p => new ProductViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CategoryName = p.CategoryName,
                BrandName = p.BrandName,
                FinalPrice = p.Price,
                IsOfferActive = false
            }).ToList();
        }

        public async Task<ProductViewModel> GetByIdAsync(int id)
        {
            var p = await _api.GetAsync<ProductResponseDTO>($"api/products/{id}");

            if (p == null) return null;

            return new ProductViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CategoryName = p.CategoryName,
                BrandName = p.BrandName,
                FinalPrice = p.Price
            };
        }

        public async Task<bool> CreateAsync(CreateProductViewModel model)
        {
            var dto = new ProductCreateDTO
            {
                Name = model.Name,
                Description = model.Description,
                Price = model.Price,
                CategoryId = model.CategoryId,
                BrandId = model.BrandId,
                StockQuantity = model.StockQuantity
            };

            return await _api.PostAsync("api/admin/products", dto);
        }

        public async Task<bool> UpdateAsync(UpdateProductViewModel model)
        {
            var dto = new ProductUpdateDTO
            {
                Id = model.Id,
                Name = model.Name,
                Description = model.Description,
                Price = model.Price,
                CategoryId = model.CategoryId,
                BrandId = model.BrandId,
                StockQuantity = model.StockQuantity
            };

            return await _api.PutAsync("api/admin/products", dto);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _api.DeleteAsync($"api/admin/products/{id}");
        }
    }
}
