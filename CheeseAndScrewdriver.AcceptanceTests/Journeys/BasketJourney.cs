using CheeseAndScrewdriver.Shopping;
using Microsoft.Extensions.DependencyInjection;

namespace CheeseAndScrewdriver.AcceptanceTests;

public sealed class BasketJourney : IDisposable
{
    private readonly IServiceScope _session;

    public Stock Stock { get; }
    public Visitor Visitor { get; }
    public ShoppingBasket Basket { get; }

    public BasketJourney(StoreHost host)
    {
        Stock = new Stock(host.Repository);
        Visitor = new Visitor(host.Client);
        _session = host.Services.CreateScope();
        Basket = new ShoppingBasket(_session.ServiceProvider.GetRequiredService<IBasket>(), host.Repository);
    }

    public void Dispose() => _session.Dispose();
}

public record BasketLineShown(string Name, string Price);

public sealed class ShoppingBasket(IBasket basket, TestProductRepository repository)
{
    public async Task Add(string productName)
    {
        var product = repository.Products.Single(p => p.Name == productName);
        await basket.AddAsync(product.Id);
    }

    public async Task<BasketView> View() => new(await basket.ViewAsync());
}

public sealed class BasketView(BasketContents contents)
{
    public Task ShowsExactlyLines(params BasketLineShown[] expected)
    {
        Assert.Equal(
            expected,
            contents.Lines.Select(line => new BasketLineShown(line.Name, line.Price.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture))));
        return Task.CompletedTask;
    }

    public Task ShowsTotal(decimal expected)
    {
        Assert.Equal(expected, contents.Total);
        return Task.CompletedTask;
    }
}
