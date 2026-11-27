using CheeseAndScrewdriver.Shopping;

namespace CheeseAndScrewdriver.AcceptanceTests.Journeys;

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
