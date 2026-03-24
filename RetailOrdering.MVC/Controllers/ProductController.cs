using Microsoft.AspNetCore.Mvc;

namespace RetailOrdering.MVC.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
