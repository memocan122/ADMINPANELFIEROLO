using BaseEntityflower.Models;

namespace BaseEntityflower.ViewModel
{
    public class HomeVm
    {
        public IEnumerable<Social> Socials { get; set; }
        public IEnumerable<Blog>Blogs { get; set; } 
         public IEnumerable<Employer> Employers { get; set; }
        public IEnumerable<Slider> Sliders { get; set; }
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<Product> Products { get; set; }
    }
}
