using Microsoft.EntityFrameworkCore;

namespace CheeseAndScrewdriver.Web.Data;

public sealed class DatabaseInitializer(IDbContextFactory<StoreDbContext> contextFactory) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        await context.Database.MigrateAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
