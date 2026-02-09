using Microsoft.EntityFrameworkCore;

namespace MyWebApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Tables go here
        public DbSet<Product> Products { get; set; }
    }

    public class Product
    {
        public int Id { get; set; }       // Primary key
        public string Name { get; set; }  // Product name
        public decimal Price { get; set; } // Product price
    }
}
