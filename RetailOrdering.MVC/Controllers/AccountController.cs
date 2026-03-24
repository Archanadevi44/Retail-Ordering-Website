using Microsoft.AspNetCore.Mvc;
using RetailOrdering.MVC.Models.Auth;
using RetailOrdering.MVC.Services;
using RetailOrdering.MVC.Helpers;

namespace RetailOrdering.MVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly AuthService _authService;

        public AccountController(AuthService authService)
        {
            _authService = authService;
        }

        // 🔐 LOGIN PAGE
        public IActionResult Login()
        {
            return View();
        }

        // 🔐 LOGIN POST
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var response = await _authService.LoginAsync(model);

            if (response == null)
            {
                ModelState.AddModelError("", "Invalid login");
                return View(model);
            }

            // ✅ STORE TOKEN + ROLE
            SessionHelper.SetToken(HttpContext, response.Token);
            SessionHelper.SetRole(HttpContext, response.Role);

            // 🔥 ROLE BASED REDIRECT
            if (response.Role == "Admin")
                return RedirectToAction("Dashboard", "Admin");

            return RedirectToAction("Index", "Product");
        }

        // 📝 REGISTER PAGE
        public IActionResult Register()
        {
            return View();
        }

        // 📝 REGISTER POST
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var success = await _authService.RegisterAsync(model);

            if (!success)
            {
                ModelState.AddModelError("", "Registration failed");
                return View(model);
            }

            // ✅ SUCCESS MESSAGE
            TempData["Success"] = "Registration successful! Please login.";

            return RedirectToAction("Login");
        }

        // 🚪 LOGOUT
        public IActionResult Logout()
        {
            SessionHelper.Clear(HttpContext);
            return RedirectToAction("Login");
        }
    }
}