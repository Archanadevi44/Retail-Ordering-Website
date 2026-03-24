using Microsoft.AspNetCore.Mvc;

namespace RetailOrdering.MVC.Controllers
{
    public class OrderController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
