using System.Diagnostics;
using BaseEntityflower.Data;
using BaseEntityflower.Models;
using BaseEntityflower.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BaseEntityflower.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApDbContext _context;
        public HomeController(ApDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            IEnumerable<Slider>slider = _context.Sliders;
            IEnumerable<Category>categories = _context.Categories;
            IEnumerable<Product>products = _context.Products.Include(m=>m.ProductImage);
            IEnumerable<Employer>employers = _context.Employers;
            IEnumerable<Blog>blogs = _context.Blogs.ToList();
            IEnumerable<Social>socials = _context.Socials.ToList();
            HomeVm homeVm = new HomeVm
            {
                
                Employers = employers,
                Sliders = slider,
                Categories = categories,
                Products = products,
                Blogs = blogs,
                Socials= socials
            };
            return View(homeVm);
        }


    }
}
