using Microsoft.AspNetCore.Mvc;

namespace BaseEntityflower.Controllers
{
    public class PortfolioController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
