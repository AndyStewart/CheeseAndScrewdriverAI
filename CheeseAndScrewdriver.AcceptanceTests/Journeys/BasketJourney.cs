namespace CheeseAndScrewdriver.AcceptanceTests.Journeys;

public sealed class BasketJourney(StoreHost host)
{
    public Stock Stock { get; } = new(host.Repository);
    public Visitor Visitor { get; } = new(host.Client);
    public ShoppingBasket Basket { get; } = new(host.Services, host.Repository);
}
