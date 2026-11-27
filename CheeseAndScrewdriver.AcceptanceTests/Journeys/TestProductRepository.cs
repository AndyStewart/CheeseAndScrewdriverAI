using CheeseAndScrewdriver.ProductBrowsing;

namespace CheeseAndScrewdriver.AcceptanceTests.Journeys;

public sealed class TestProductRepository : IProductRepository
{
    public IReadOnlyList<Product> Products { get; set; } = [];

    public Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(Products);
}
