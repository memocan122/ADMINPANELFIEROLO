using BaseEntityflower.Models;
using Microsoft.EntityFrameworkCore;

namespace BaseEntityflower.Data
{
    public class ApDbContext:DbContext

    {
        public ApDbContext(DbContextOptions<ApDbContext>options):base(options)
        {
            
        }

        public DbSet<Social> Socials { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Employer> Employers { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }

        public DbSet<Slider> Sliders { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}
