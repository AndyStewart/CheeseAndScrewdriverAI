using CheeseAndScrewdriver.ProductBrowsing;

namespace CheeseAndScrewdriver.AcceptanceTests.Journeys;

public sealed class Stock(TestProductRepository repository)
{
    public Task Cheeses(params StockedCheese[] cheeses)
    {
        SetCategory<Cheese>(cheeses.Select(cheese => new Cheese
        {
            Name = cheese.Name,
            Description = cheese.Description,
            Price = cheese.Price,
            ExpiryDate = cheese.ExpiryDate
        }));
        return Task.CompletedTask;
    }

    public Task NoCheeses() => Cheeses();

    public Task Screwdrivers(params StockedScrewdriver[] screwdrivers)
    {
        SetCategory<Screwdriver>(screwdrivers.Select(screwdriver => new Screwdriver
        {
            Name = screwdriver.Name,
            Description = screwdriver.Description,
            Price = screwdriver.Price
        }));
        return Task.CompletedTask;
    }

    public Task NoScrewdrivers() => Screwdrivers();

    private void SetCategory<TProduct>(IEnumerable<Product> products)
        where TProduct : Product
    {
        var all = repository.Products
            .Where(product => product is not TProduct)
            .Concat(products)
            .ToArray();
        for (var i = 0; i < all.Length; i++)
        {
            all[i].Id = i + 1;
        }
        repository.Products = all;
    }
}
