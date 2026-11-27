using CheeseAndScrewdriver.ProductBrowsing;
using Microsoft.EntityFrameworkCore;

namespace CheeseAndScrewdriver.Web.Data;

public sealed class ProductRepository(IDbContextFactory<StoreDbContext> contextFactory) : IProductRepository
{
    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Products.AsNoTracking().ToListAsync(cancellationToken);
    }
}
