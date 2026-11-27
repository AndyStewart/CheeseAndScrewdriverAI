using CheeseAndScrewdriver.Shopping;
using Microsoft.Extensions.DependencyInjection;

namespace CheeseAndScrewdriver.AcceptanceTests.Journeys;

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
