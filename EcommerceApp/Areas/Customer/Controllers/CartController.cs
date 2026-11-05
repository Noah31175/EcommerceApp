using Microsoft.AspNetCore.Mvc;

namespace EnigmaBooks.Areas.Customer.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
