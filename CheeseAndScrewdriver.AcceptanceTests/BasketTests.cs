using CheeseAndScrewdriver.AcceptanceTests.Journeys;

namespace CheeseAndScrewdriver.AcceptanceTests;

public class BasketTests : IDisposable
{
    private readonly StoreHost _host = new();
    private readonly BasketJourney _journey;
    public BasketTests() => _journey = new(_host);

    private Stock Stock => _journey.Stock;
    private Visitor Visitor => _journey.Visitor;
    private ShoppingBasket Basket => _journey.Basket;

    [Fact]
    public async Task Visitor_adds_a_product_and_sees_it_in_the_basket_with_the_total()
    {
        await Stock.Cheeses(new StockedCheese("Cheddar", "Mature and crumbly", 4.50m));
        await Stock.Screwdrivers(new StockedScrewdriver("Phillips No. 2", "Cross-head", 6.75m));

        await Basket.Add("Cheddar");
        await Basket.Add("Phillips No. 2");

        var selection = await Visitor.BrowseProducts();
        await selection.ShowsBasketLines(
            new BasketLineShown("Cheddar", "£4.50"),
            new BasketLineShown("Phillips No. 2", "£6.75"));
        await selection.ShowsBasketTotal("Total: £11.25");
    }

    [Fact]
    public async Task Visitor_adding_the_same_product_twice_sees_two_separate_lines()
    {
        await Stock.Cheeses(new StockedCheese("Brie", "Soft and creamy", 3.25m));
        await Stock.NoScrewdrivers();

        await Basket.Add("Brie");
        await Basket.Add("Brie");

        var basket = await Basket.View();
        Assert.Equal(["Brie", "Brie"], basket.Lines.Select(line => line.Name));
        Assert.Equal(6.50m, basket.Total);
    }

    [Fact]
    public async Task Visitor_with_nothing_added_sees_an_empty_basket_on_the_product_page()
    {
        await Stock.Cheeses(new StockedCheese("Cheddar", "Mature and crumbly", 4.50m));
        await Stock.NoScrewdrivers();

        var selection = await Visitor.BrowseProducts();

        await selection.ShowsEmptyBasket();
    }

    public void Dispose()
    {
        _host.Dispose();
        GC.SuppressFinalize(this);
    }
}
