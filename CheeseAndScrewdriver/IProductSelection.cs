using CheeseAndScrewdriver.ProductBrowsing;

namespace CheeseAndScrewdriver;

public interface IProductSelection
{
    Task<IReadOnlyList<ProductSummaryDto>> BrowseAsync(CancellationToken cancellationToken = default);
}
