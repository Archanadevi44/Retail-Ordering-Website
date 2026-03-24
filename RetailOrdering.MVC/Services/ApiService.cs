using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using RetailOrdering.MVC.Helpers;
using RetailOrdering.MVC.Services.Interfaces;

namespace RetailOrdering.MVC.Services
{
    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string _baseUrl;

        public ApiService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor, IConfiguration config)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
            _baseUrl = config["ApiSettings:BaseUrl"];
        }

        private void AddToken()
        {
            var token = SessionHelper.GetToken(_httpContextAccessor.HttpContext);
            if (!string.IsNullOrEmpty(token))
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        private string GetFullUrl(string endpoint) => endpoint.StartsWith("http") ? endpoint : $"{_baseUrl}{endpoint}";

        public async Task<T> GetAsync<T>(string endpoint)
        {
            AddToken();
            var response = await _httpClient.GetAsync(GetFullUrl(endpoint));
            if (!response.IsSuccessStatusCode) return default;
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<T> PostAsync<T>(string endpoint, object data)
        {
            AddToken();
            var content = new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(GetFullUrl(endpoint), content);
            if (!response.IsSuccessStatusCode) return default;
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<bool> PostAsync(string endpoint, object data)
        {
            AddToken();
            var content = new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(GetFullUrl(endpoint), content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> PutAsync(string endpoint, object data)
        {
            AddToken();
            var content = new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync(GetFullUrl(endpoint), content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(string endpoint)
        {
            AddToken();
            var response = await _httpClient.DeleteAsync(GetFullUrl(endpoint));
            return response.IsSuccessStatusCode;
        }
    }
}