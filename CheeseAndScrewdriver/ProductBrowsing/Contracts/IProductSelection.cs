namespace CheeseAndScrewdriver.ProductBrowsing.Contracts;

public interface IProductSelection
{
    Task<IReadOnlyList<ProductSummary>> BrowseAsync(CancellationToken cancellationToken = default);
}
