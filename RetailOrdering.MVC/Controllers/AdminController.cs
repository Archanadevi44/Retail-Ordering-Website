using Microsoft.AspNetCore.Mvc;
using RetailOrdering.MVC.Models.Admin;
using RetailOrdering.MVC.Models.Coupon;
using RetailOrdering.MVC.Models.Product;
using RetailOrdering.MVC.Services;
using System.Threading.Tasks;

namespace RetailOrdering.MVC.Controllers
{
    public class AdminController : Controller
    {
        private readonly AdminService _adminService;
        private readonly ProductService _productService;

        public AdminController(AdminService adminService, ProductService productService)
        {
            _adminService = adminService;
            _productService = productService;
        }

        // GET: Admin Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var dashboard = await _adminService.GetDashboardAsync();
            return View(dashboard);
        }

        // POST: Create Coupon (already exists)
        [HttpPost]
        public async Task<IActionResult> CreateCoupon(CreateCouponViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Invalid input!";
                var dashboardVM = await _adminService.GetDashboardAsync();
                return View("Dashboard", dashboardVM);
            }

            var success = await _adminService.CreateCouponAsync(model);
            TempData["Message"] = success ? "Coupon created successfully!" : "Failed to create coupon.";

            var updatedDashboard = await _adminService.GetDashboardAsync();
            return View("Dashboard", updatedDashboard);
        }

        // POST: Create Product
        [HttpPost]
        public async Task<IActionResult> CreateProduct(ProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Reload dashboard with current data
                var dashboardVM = await _adminService.GetDashboardAsync();
                TempData["Error"] = "Please fill all required fields.";
                return View("Dashboard", dashboardVM);
            }

            // Map ProductViewModel to CreateProductViewModel
            var createModel = new CreateProductViewModel
            {
                Name = model.Name,
                Description = model.Description,
                Price = model.Price,
                CategoryId = model.Id,
                
            };

            var success = await _productService.CreateAsync(createModel);

            // Reload dashboard
            var updatedDashboard = await _adminService.GetDashboardAsync();
            TempData["Message"] = success ? "Product added successfully!" : "Failed to add product.";
            return View("Dashboard", updatedDashboard);
        }

        // Optional: Delete Product
        [HttpPost]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var success = await _productService.DeleteAsync(id);
            var updatedDashboard = await _adminService.GetDashboardAsync();
            TempData["Message"] = success ? "Product deleted successfully!" : "Failed to delete product.";
            return View("Dashboard", updatedDashboard);
        }

        // Optional: Update Product (if you implement an edit form)
        [HttpPost]
        public async Task<IActionResult> UpdateProduct(UpdateProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var dashboardVM = await _adminService.GetDashboardAsync();
                TempData["Error"] = "Invalid data!";
                return View("Dashboard", dashboardVM);
            }

            var success = await _productService.UpdateAsync(model);
            var updatedDashboard = await _adminService.GetDashboardAsync();
            TempData["Message"] = success ? "Product updated successfully!" : "Failed to update product.";
            return View("Dashboard", updatedDashboard);
        }
    }
}