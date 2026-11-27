using CheeseAndScrewdriver.ProductBrowsing;

namespace CheeseAndScrewdriver.AcceptanceTests.Journeys;

public sealed class Stock(TestProductRepository repository)
{
    public Task Cheeses(params StockedCheese[] cheeses)
    {
        SetCategory(ProductCategory.Cheese, cheeses.Select(cheese => new Product
        {
            Name = cheese.Name,
            Description = cheese.Description,
            Price = cheese.Price,
            Category = ProductCategory.Cheese,
            ExpiryDate = cheese.ExpiryDate
        }));
        return Task.CompletedTask;
    }

    public Task NoCheeses() => Cheeses();

    public Task Screwdrivers(params StockedScrewdriver[] screwdrivers)
    {
        SetCategory(ProductCategory.Screwdriver, screwdrivers.Select(screwdriver => new Product
        {
            Name = screwdriver.Name,
            Description = screwdriver.Description,
            Price = screwdriver.Price,
            Category = ProductCategory.Screwdriver
        }));
        return Task.CompletedTask;
    }

    public Task NoScrewdrivers() => Screwdrivers();

    private void SetCategory(ProductCategory category, IEnumerable<Product> products)
    {
        var all = repository.Products
            .Where(product => product.Category != category)
            .Concat(products)
            .ToArray();
        for (var i = 0; i < all.Length; i++)
        {
            all[i].Id = i + 1;
        }
        repository.Products = all;
    }
}
