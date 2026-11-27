using CheeseAndScrewdriver.ProductBrowsing;
using CheeseAndScrewdriver.Web.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CheeseAndScrewdriver.AcceptanceTests;

public class ProductPersistenceTests
{
    [Fact]
    public async Task Offered_products_can_be_stored_and_reloaded_with_encapsulated_state()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<StoreDbContext>().UseSqlite(connection).Options;
        await using var context = new StoreDbContext(options);
        await context.Database.EnsureCreatedAsync();
        Product[] offered =
        [
            Cheese.OfferForSale(0, "Stilton", "Blue and crumbly", 5.25m, new DateOnly(2030, 4, 10)),
            Screwdriver.OfferForSale(0, "Pozidriv No. 2", "For cross-recess screws", 7.50m)
        ];
        context.Products.AddRange(offered);

        await context.SaveChangesAsync();
        var ids = offered.Select(product => product.Id).ToArray();
        Assert.All(ids, id => Assert.True(id > 0));
        context.ChangeTracker.Clear();
        var reloaded = await context.Products.Where(product => ids.Contains(product.Id)).ToDictionaryAsync(product => product.Id);

        Assert.All(offered, product =>
        {
            var stored = reloaded[product.Id];
            Assert.IsType(product.GetType(), stored);
            Assert.NotSame(product, stored);
            Assert.Equivalent(product, stored, strict: true);
        });
    }
}
