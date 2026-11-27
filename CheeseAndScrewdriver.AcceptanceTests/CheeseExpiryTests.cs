using CheeseAndScrewdriver.AcceptanceTests.Journeys;

namespace CheeseAndScrewdriver.AcceptanceTests;

public class CheeseExpiryTests : IDisposable
{
    private readonly StoreHost _host = new();
    private readonly BasketJourney _journey;

    public CheeseExpiryTests() => _journey = new(_host);

    [Fact]
    public async Task Visitor_sees_a_formatted_expiry_date_for_each_cheese_but_not_screwdrivers()
    {
        await _journey.Stock.Cheeses(
            new StockedCheese("Cheddar", "Mature and crumbly", 4.50m, new DateOnly(2030, 2, 1)),
            new StockedCheese("Brie", "Soft and creamy", 3.25m, new DateOnly(2031, 12, 14)));
        await _journey.Stock.Screwdrivers(new StockedScrewdriver("Phillips No. 2", "Cross-head", 6.75m));

        var selection = await _journey.Visitor.BrowseProducts();

        selection.ShowsNoExpiryFor("Phillips No. 2");
        selection.ShowsExpiryDate("Cheddar", new DateOnly(2030, 2, 1));
        selection.ShowsExpiryDate("Brie", new DateOnly(2031, 12, 14));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(3)]
    public async Task Visitor_sees_going_off_soon_for_cheese_expiring_today_or_within_three_days(int daysUntilExpiry)
    {
        var expiry = TodayInUk().AddDays(daysUntilExpiry);
        await _journey.Stock.Cheeses(new StockedCheese("Cheddar", "Mature and crumbly", 4.50m, expiry));
        await _journey.Stock.NoScrewdrivers();

        var selection = await _journey.Visitor.BrowseProducts();

        selection.ShowsGoingOffSoon("Cheddar");
        selection.ShowsExpiryDate("Cheddar", expiry);
    }

    [Fact]
    public async Task Visitor_sees_no_expiry_status_for_cheese_expiring_after_three_days()
    {
        var expiry = TodayInUk().AddDays(4);
        await _journey.Stock.Cheeses(new StockedCheese("Cheddar", "Mature and crumbly", 4.50m, expiry));
        await _journey.Stock.NoScrewdrivers();

        var selection = await _journey.Visitor.BrowseProducts();

        selection.ShowsNoExpiryStatus("Cheddar");
        selection.ShowsExpiryDate("Cheddar", expiry);
    }

    [Fact]
    public async Task Visitor_sees_expired_cheese_and_can_add_it_to_the_basket()
    {
        var expiry = TodayInUk().AddDays(-1);
        await _journey.Stock.Cheeses(new StockedCheese("Cheddar", "Mature and crumbly", 4.50m, expiry));
        await _journey.Stock.NoScrewdrivers();
        await _journey.Basket.Add("Cheddar");

        var selection = await _journey.Visitor.BrowseProducts();

        selection.ShowsExpired("Cheddar");
        selection.ShowsExpiryDate("Cheddar", expiry);
        await selection.ShowsBasketLines(new BasketLineShown("Cheddar", "£4.50"));
        selection.ShowsNoExpiryInBasket();
    }

    [Fact]
    public async Task Visitor_sees_expiry_only_in_the_product_list_not_the_basket()
    {
        var expiry = TodayInUk();
        await _journey.Stock.Cheeses(new StockedCheese("Cheddar", "Mature and crumbly", 4.50m, expiry));
        await _journey.Stock.NoScrewdrivers();
        await _journey.Basket.Add("Cheddar");

        var selection = await _journey.Visitor.BrowseProducts();

        await selection.ShowsBasketLines(new BasketLineShown("Cheddar", "£4.50"));
        selection.ShowsNoExpiryInBasket();
        selection.ShowsExpiryDate("Cheddar", expiry);
    }

    private static DateOnly TodayInUk() =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(
            DateTimeOffset.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("Europe/London")).DateTime);

    public void Dispose()
    {
        _host.Dispose();
        GC.SuppressFinalize(this);
    }
}
