using CheeseAndScrewdriver.CheeseBrowsing;
using Microsoft.EntityFrameworkCore;

namespace CheeseAndScrewdriver.Web.Data;

public sealed class CheeseRepository(IDbContextFactory<StoreDbContext> contextFactory) : ICheeseRepository
{
    public async Task<IReadOnlyList<Cheese>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Cheeses.AsNoTracking().ToListAsync(cancellationToken);
    }
}
