using RetailOrdering.MVC.Models.Auth;
using RetailOrdering.MVC.Services.Interfaces;
using RetailOrdering.API.DTOs.Auth;

namespace RetailOrdering.MVC.Services
{
    public class AuthService
    {
        private readonly IApiService _api;

        public AuthService(IApiService api)
        {
            _api = api;
        }

        public async Task<AuthResponseDTO> LoginAsync(LoginViewModel model)
        {
            var dto = new LoginDTO
            {
                Email = model.Email,
                Password = model.Password
            };

            return await _api.PostAsync<AuthResponseDTO>("api/auth/login", dto);
        }

        public async Task<bool> RegisterAsync(RegisterViewModel model)
        {
            var dto = new RegisterDTO
            {
                Name = model.Name,
                Email = model.Email,
                Password = model.Password
            };

            return await _api.PostAsync("api/auth/register", dto);
        }
    }
}