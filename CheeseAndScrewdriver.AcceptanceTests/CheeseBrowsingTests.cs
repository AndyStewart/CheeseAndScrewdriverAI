namespace CheeseAndScrewdriver.AcceptanceTests;

public class CheeseBrowsingTests : IDisposable
{
    private readonly BrowsingJourney _journey = new();
    private Stock Stock => _journey.Stock;
    private Visitor Visitor => _journey.Visitor;

    [Fact]
    public async Task Visitor_browses_the_full_cheese_selection_without_signing_in()
    {
        await Stock.Cheeses(
            Cheese("Cheddar", "Mature and crumbly", 4.50m),
            Cheese("Brie", "Soft and creamy", 3.25m));

        var selection = await Visitor.BrowseCheeses();

        await selection.ShowsExactly(
            CheeseDisplayed("Cheddar", "Mature and crumbly", "£4.50 per item"),
            CheeseDisplayed("Brie", "Soft and creamy", "£3.25 per item"));
    }

    [Fact]
    public async Task Visitor_browses_an_empty_cheese_selection()
    {
        await Stock.NoCheeses();

        var selection = await Visitor.BrowseCheeses();

        await selection.ShowsEmpty("No cheese available");
    }

    private static StockedCheese Cheese(string name, string description, decimal price) =>
        new(name, description, price);

    private static DisplayedCheese CheeseDisplayed(string name, string description, string price) =>
        new(name, description, price);

    public void Dispose()
    {
        _journey.Dispose();
        GC.SuppressFinalize(this);
    }
}
