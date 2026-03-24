using Microsoft.AspNetCore.Mvc;

namespace RetailOrdering.MVC.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
