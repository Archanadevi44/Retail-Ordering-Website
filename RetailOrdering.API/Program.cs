using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using RetailOrdering.API.Configurations;
using RetailOrdering.API.Data;
using RetailOrdering.API.Helpers;
using RetailOrdering.API.Models;
using RetailOrdering.API.Repositories;
using RetailOrdering.API.Repositories.Interfaces;
using RetailOrdering.API.Services;
using RetailOrdering.API.Services.Interface;
using RetailOrdering.API.Services.Interfaces; // ✅ correct namespace
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------
// 1️⃣ Add Database
// -----------------------------------------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// -----------------------------------------------------------
// 2️⃣ Configure JWT Settings from appsettings.json
// -----------------------------------------------------------
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();
var key = Encoding.UTF8.GetBytes(jwtSettings.SecretKey);

// -----------------------------------------------------------
// 3️⃣ JWT Authentication
// -----------------------------------------------------------
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

// -----------------------------------------------------------
// 4️⃣ Dependency Injection (Services + Repositories)
// -----------------------------------------------------------

// Auth & User
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Product, Order, Cart, Coupon
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<ICouponRepository, CouponRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ICouponService, CouponService>();
builder.Services.AddScoped<ICartService, CartService>();

// Admin Service ✅
builder.Services.AddScoped<IAdminService, AdminService>();

// Review
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IReviewService, ReviewService>();

// -----------------------------------------------------------
// 5️⃣ Helpers
// -----------------------------------------------------------
builder.Services.AddSingleton<PasswordHasher>();
builder.Services.AddSingleton<JwtHelper>(sp =>
{
    var options = sp.GetRequiredService<IOptions<JwtSettings>>();
    return new JwtHelper(options.Value);
});

// -----------------------------------------------------------
// 6️⃣ Controllers & Swagger
// -----------------------------------------------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var frontendUrl = builder.Configuration["FrontendUrl"] ?? "http://localhost:7105";

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(frontendUrl)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// -----------------------------------------------------------
// 7️⃣ Build App
// -----------------------------------------------------------
var app = builder.Build();

// -----------------------------------------------------------
// 8️⃣ Seed Default Admin User from appsettings.json
// -----------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<PasswordHasher>();
    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

    var adminEmail = config["DefaultAdmin:Email"];
    var adminExists = await context.Users.AnyAsync(u => u.Email == adminEmail);

    if (!adminExists)
    {
        var admin = new User
        {
            Name = config["DefaultAdmin:Name"],
            Email = adminEmail,
            PasswordHash = hasher.HashPassword(config["DefaultAdmin:Password"]),
            Role = "Admin",
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(admin);
        await context.SaveChangesAsync();
    }
}

// -----------------------------------------------------------
// 9️⃣ Middlewares
// -----------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.UseHttpsRedirection();
app.UseAuthentication(); // Must come before UseAuthorization
app.UseAuthorization();

app.MapControllers();

app.Run();