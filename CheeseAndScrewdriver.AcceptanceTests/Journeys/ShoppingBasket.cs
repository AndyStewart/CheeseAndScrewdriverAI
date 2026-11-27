using CheeseAndScrewdriver.Shopping.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace CheeseAndScrewdriver.AcceptanceTests.Journeys;

public sealed class ShoppingBasket(IServiceProvider services, TestProductRepository repository)
{
    public async Task Add(string productName)
    {
        var product = repository.Products.Single(p => p.Name == productName);
        await services.GetRequiredService<IBasket>().AddAsync(product.Id);
    }

    public Task<BasketContents> View() => services.GetRequiredService<IBasket>().ViewAsync();
}
