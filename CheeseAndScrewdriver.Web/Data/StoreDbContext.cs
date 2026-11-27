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
            Cheese.OfferForSale(1, "Cheddar", "Mature and crumbly", 4.50m, new DateOnly(2026, 11, 29)),
            Cheese.OfferForSale(2, "Brie", "Soft and creamy", 3.25m, new DateOnly(2026, 12, 10)));
        modelBuilder.Entity<Screwdriver>().HasData(
            Screwdriver.OfferForSale(3, "Phillips No. 2", "Cross-head for everyday screws", 6.75m),
            Screwdriver.OfferForSale(4, "Flathead 5mm", "Slotted driver for flat screws", 5.00m));
    }
}
