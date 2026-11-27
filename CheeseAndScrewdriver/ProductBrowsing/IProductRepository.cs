namespace CheeseAndScrewdriver.ProductBrowsing;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default);
}
