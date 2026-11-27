using CheeseAndScrewdriver.ProductBrowsing;
using Microsoft.EntityFrameworkCore;

namespace CheeseAndScrewdriver.Web.Data;

public class StoreDbContext(DbContextOptions<StoreDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(product =>
        {
            // Acceptance-test scaffold; persistence will be added with the expiry feature.
            product.Ignore(p => p.ExpiryDate);
            product.Property(p => p.Name).IsRequired();
            product.Property(p => p.Description).IsRequired();
            product.Property(p => p.Price).HasPrecision(18, 2);
            product.HasData(
                new Product { Id = 1, Name = "Cheddar", Description = "Mature and crumbly", Price = 4.50m, Category = ProductCategory.Cheese },
                new Product { Id = 2, Name = "Brie", Description = "Soft and creamy", Price = 3.25m, Category = ProductCategory.Cheese },
                new Product { Id = 3, Name = "Phillips No. 2", Description = "Cross-head for everyday screws", Price = 6.75m, Category = ProductCategory.Screwdriver },
                new Product { Id = 4, Name = "Flathead 5mm", Description = "Slotted driver for flat screws", Price = 5.00m, Category = ProductCategory.Screwdriver });
        });
    }
}
