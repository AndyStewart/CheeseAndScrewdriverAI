namespace CheeseAndScrewdriver.ProductBrowsing;

public sealed class ProductSelection(IProductRepository products) : IProductSelection
{
    public Task<IReadOnlyList<Product>> BrowseAsync(CancellationToken cancellationToken = default) =>
        products.GetAllAsync(cancellationToken);
}
