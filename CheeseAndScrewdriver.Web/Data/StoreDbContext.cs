using CheeseAndScrewdriver.CheeseBrowsing;
using Microsoft.EntityFrameworkCore;

namespace CheeseAndScrewdriver.Web.Data;

public class StoreDbContext(DbContextOptions<StoreDbContext> options) : DbContext(options)
{
    public DbSet<Cheese> Cheeses => Set<Cheese>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cheese>(cheese =>
        {
            cheese.Property(c => c.Name).IsRequired();
            cheese.Property(c => c.Description).IsRequired();
            cheese.Property(c => c.Price).HasPrecision(18, 2);
            cheese.HasData(
                new Cheese { Id = 1, Name = "Cheddar", Description = "Mature and crumbly", Price = 4.50m },
                new Cheese { Id = 2, Name = "Brie", Description = "Soft and creamy", Price = 3.25m });
        });
    }
}
