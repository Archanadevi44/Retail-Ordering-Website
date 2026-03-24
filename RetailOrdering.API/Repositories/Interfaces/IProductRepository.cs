using RetailOrdering.API.Models;

namespace RetailOrdering.API.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<Product> GetByIdAsync(int id);
        Task<Product> GetByNameAsync(string name);

        Task<IEnumerable<Product>> GetAllAsync(); // ✅ REQUIRED

        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}