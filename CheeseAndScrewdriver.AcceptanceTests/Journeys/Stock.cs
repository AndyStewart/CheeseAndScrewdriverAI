using CheeseAndScrewdriver.ProductBrowsing;

namespace CheeseAndScrewdriver.AcceptanceTests.Journeys;

public sealed class Stock(TestProductRepository repository)
{
    public Task Cheeses(params StockedCheese[] cheeses)
    {
        var firstId = NextProductId();
        SetCategory<Cheese>(cheeses.Select((cheese, index) => Cheese.OfferForSale(
            firstId + index, cheese.Name, cheese.Description, cheese.Price, cheese.ExpiryDate)));
        return Task.CompletedTask;
    }

    public Task NoCheeses() => Cheeses();

    public Task Screwdrivers(params StockedScrewdriver[] screwdrivers)
    {
        var firstId = NextProductId();
        SetCategory<Screwdriver>(screwdrivers.Select((screwdriver, index) => Screwdriver.OfferForSale(
            firstId + index, screwdriver.Name, screwdriver.Description, screwdriver.Price)));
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
        repository.Products = all;
    }

    private int NextProductId() => repository.Products.Select(product => product.Id).DefaultIfEmpty().Max() + 1;
}
