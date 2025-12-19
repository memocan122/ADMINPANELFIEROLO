namespace BaseEntityflower.Models
{
    public class Product:BaseEntity
    {
        public string ProductName { get; set; }
        public int ProductCount { get; set; }
        public double Price { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public ICollection<ProductImage> ProductImage { get; set; }
    }
}
