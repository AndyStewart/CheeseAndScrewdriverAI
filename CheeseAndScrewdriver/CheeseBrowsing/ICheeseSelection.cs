namespace CheeseAndScrewdriver.CheeseBrowsing;

public interface ICheeseSelection
{
    Task<IReadOnlyList<Cheese>> BrowseAsync(CancellationToken cancellationToken = default);
}
