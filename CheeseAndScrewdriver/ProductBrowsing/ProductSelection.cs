using CheeseAndScrewdriver.ProductBrowsing.Contracts;

namespace CheeseAndScrewdriver.ProductBrowsing;

public sealed class ProductSelection(IProductRepository products, TimeProvider clock) : IProductSelection
{
    private static readonly TimeZoneInfo _ukTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");

    public async Task<IReadOnlyList<ProductSummary>> BrowseAsync(CancellationToken cancellationToken = default)
    {
        var selection = await products.GetAllAsync(cancellationToken);
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(clock.GetUtcNow(), _ukTimeZone).DateTime);
        return selection.Select(product => new ProductSummary(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            (product as Cheese)?.ExpiryDate,
            (product as Cheese)?.ExpiryStatusOn(today))).ToArray();
    }
}
