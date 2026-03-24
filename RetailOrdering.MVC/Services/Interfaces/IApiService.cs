using System.Threading.Tasks;

namespace RetailOrdering.MVC.Services.Interfaces
{
    public interface IApiService
    {
        Task<T> GetAsync<T>(string endpoint);
        Task<T> PostAsync<T>(string endpoint, object data);
        Task<bool> PostAsync(string endpoint, object data);
        Task<bool> PutAsync(string endpoint, object data);
        Task<bool> DeleteAsync(string endpoint);
    }
}