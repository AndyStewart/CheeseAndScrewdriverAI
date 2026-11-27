namespace CheeseAndScrewdriver.CheeseBrowsing;

public sealed class CheeseSelection(ICheeseRepository cheeses) : ICheeseSelection
{
    public Task<IReadOnlyList<Cheese>> BrowseAsync(CancellationToken cancellationToken = default) =>
        cheeses.GetAllAsync(cancellationToken);
}
