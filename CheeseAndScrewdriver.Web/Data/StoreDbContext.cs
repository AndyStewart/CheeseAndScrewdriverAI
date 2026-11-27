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
            product.Property(p => p.Name).IsRequired();
            product.Property(p => p.Description).IsRequired();
            product.Property(p => p.Price).HasPrecision(18, 2);
            product.HasDiscriminator<ProductCategory>("Category")
                .HasValue<Cheese>(ProductCategory.Cheese)
                .HasValue<Screwdriver>(ProductCategory.Screwdriver);
            product.ToTable(table => table.HasCheckConstraint("CK_Products_CheeseExpiryDate", "[Category] <> 0 OR [ExpiryDate] IS NOT NULL"));
        });

        modelBuilder.Entity<Cheese>().HasData(
            new Cheese { Id = 1, Name = "Cheddar", Description = "Mature and crumbly", Price = 4.50m, ExpiryDate = new DateOnly(2026, 11, 29) },
            new Cheese { Id = 2, Name = "Brie", Description = "Soft and creamy", Price = 3.25m, ExpiryDate = new DateOnly(2026, 12, 10) });
        modelBuilder.Entity<Screwdriver>().HasData(
            new Screwdriver { Id = 3, Name = "Phillips No. 2", Description = "Cross-head for everyday screws", Price = 6.75m },
            new Screwdriver { Id = 4, Name = "Flathead 5mm", Description = "Slotted driver for flat screws", Price = 5.00m });
    }
}
