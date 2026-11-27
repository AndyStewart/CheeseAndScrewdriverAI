using CheeseAndScrewdriver.AcceptanceTests.Journeys;

namespace CheeseAndScrewdriver.AcceptanceTests;

public class ProductBrowsingTests : IDisposable
{
    private readonly StoreHost _host = new();
    private readonly BrowsingJourney _journey;
    public ProductBrowsingTests() => _journey = new(_host);

    private Stock Stock => _journey.Stock;
    private Visitor Visitor => _journey.Visitor;

    [Fact]
    public async Task Visitor_browses_cheeses_and_screwdrivers_in_one_list_without_signing_in()
    {
        await Stock.Cheeses(
            Cheese("Cheddar", "Mature and crumbly", 4.50m),
            Cheese("Brie", "Soft and creamy", 3.25m));
        await Stock.Screwdrivers(
            Screwdriver("Phillips No. 2", "Cross-head for everyday screws", 6.75m));

        var selection = await Visitor.BrowseProducts();

        await selection.ShowsExactly(
            CheeseDisplayed("Cheddar", "Mature and crumbly", "£4.50 per item"),
            CheeseDisplayed("Brie", "Soft and creamy", "£3.25 per item"),
            ScrewdriverDisplayed("Phillips No. 2", "Cross-head for everyday screws", "£6.75 per item"));
    }

    [Fact]
    public async Task Visitor_browses_when_only_cheeses_are_available()
    {
        await Stock.Cheeses(Cheese("Cheddar", "Mature and crumbly", 4.50m));
        await Stock.NoScrewdrivers();

        var selection = await Visitor.BrowseProducts();

        await selection.ShowsExactly(CheeseDisplayed("Cheddar", "Mature and crumbly", "£4.50 per item"));
        await selection.ShowsNoEmptyMessage();
    }

    [Fact]
    public async Task Visitor_browses_when_only_screwdrivers_are_available()
    {
        await Stock.NoCheeses();
        await Stock.Screwdrivers(Screwdriver("Flathead 5mm", "Slotted driver for flat screws", 5.00m));

        var selection = await Visitor.BrowseProducts();

        await selection.ShowsExactly(ScrewdriverDisplayed("Flathead 5mm", "Slotted driver for flat screws", "£5.00 per item"));
        await selection.ShowsNoEmptyMessage();
    }

    [Fact]
    public async Task Visitor_browses_when_no_products_are_available()
    {
        await Stock.NoCheeses();
        await Stock.NoScrewdrivers();

        var selection = await Visitor.BrowseProducts();

        await selection.ShowsEmpty("No products available");
    }

    private static StockedCheese Cheese(string name, string description, decimal price) =>
        new(name, description, price);

    private static StockedScrewdriver Screwdriver(string name, string description, decimal price) =>
        new(name, description, price);

    private static DisplayedCheese CheeseDisplayed(string name, string description, string price) =>
        new(name, description, price);

    private static DisplayedScrewdriver ScrewdriverDisplayed(string name, string description, string price) =>
        new(name, description, price);

    public void Dispose()
    {
        _host.Dispose();
        GC.SuppressFinalize(this);
    }
}
