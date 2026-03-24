using Microsoft.EntityFrameworkCore;
using RetailOrdering.API.Data;
using RetailOrdering.API.DTOs.Auth;
using RetailOrdering.API.Helpers;
using RetailOrdering.API.Models;
using RetailOrdering.API.Services.Interfaces;
using System.Text.RegularExpressions;

namespace RetailOrdering.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher _hasher;
        private readonly JwtHelper _jwt;

        public AuthService(AppDbContext context, PasswordHasher hasher, JwtHelper jwt)
        {
            _context = context;
            _hasher = hasher;
            _jwt = jwt;
        }


        // REGISTER

        public async Task<AuthResponseDTO> RegisterAsync(RegisterDTO dto)
        {
            // Check if email already exists
            var exists = await _context.Users.AnyAsync(u => u.Email == dto.Email);
            if (exists)
                throw new Exception("Email already registered.");

            // Validate password
            if (!IsValidPassword(dto.Password))
                throw new Exception("Password must be at least 8 chars, include upper, lower, number, and special char.");

            string hashedPassword = _hasher.HashPassword(dto.Password);

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = hashedPassword,
                Role = "Customer"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return new AuthResponseDTO
            {
                Email = user.Email,
                Role = user.Role,
                Token = _jwt.GenerateToken(user)
            };
        }


        // LOGIN

        public async Task<AuthResponseDTO> LoginAsync(LoginDTO dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                throw new Exception("Invalid email or password.");

            bool isPasswordValid = _hasher.VerifyPassword(dto.Password, user.PasswordHash);

            if (!isPasswordValid)
                throw new Exception("Invalid email or password.");

            return new AuthResponseDTO
            {
                Email = user.Email,
                Role = user.Role,
                Token = _jwt.GenerateToken(user)
            };
        }

        // -----------------------------------------------------------
        // PASSWORD VALIDATION
        // -----------------------------------------------------------
        private bool IsValidPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
                return false;

            bool hasUpper = Regex.IsMatch(password, "[A-Z]");
            bool hasLower = Regex.IsMatch(password, "[a-z]");
            bool hasDigit = Regex.IsMatch(password, "[0-9]");
            bool hasSpecial = Regex.IsMatch(password, "[^a-zA-Z0-9]");

            return hasUpper && hasLower && hasDigit && hasSpecial;
        }
    }
}