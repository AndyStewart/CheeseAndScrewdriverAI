using CheeseAndScrewdriver.Shopping;

namespace CheeseAndScrewdriver.AcceptanceTests.Journeys;

public sealed class ShoppingBasket(IBasket basket, TestProductRepository repository)
{
    public async Task Add(string productName)
    {
        var product = repository.Products.Single(p => p.Name == productName);
        await basket.AddAsync(product.Id);
    }

    public async Task<BasketView> View() => new(await basket.ViewAsync());
}
