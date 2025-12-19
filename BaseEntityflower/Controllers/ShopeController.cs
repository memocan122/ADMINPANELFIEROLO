using Microsoft.AspNetCore.Mvc;

namespace BaseEntityflower.Controllers
{
    public class ShopeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
