namespace CheeseAndScrewdriver.ProductBrowsing;

public interface IProductSelection
{
    Task<IReadOnlyList<Product>> BrowseAsync(CancellationToken cancellationToken = default);
}
