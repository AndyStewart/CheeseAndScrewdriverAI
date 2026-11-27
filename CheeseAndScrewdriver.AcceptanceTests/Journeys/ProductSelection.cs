using AngleSharp.Dom;
using CheeseAndScrewdriver.ProductBrowsing;
using System.Globalization;
using System.Text.RegularExpressions;

namespace CheeseAndScrewdriver.AcceptanceTests.Journeys;

public sealed class ProductSelection(IDocument document)
{
    private static readonly Regex _datePattern = new(@"(?<!\d)\d{2}/\d{2}/\d{4}(?!\d)");

    public Task ShowsExactly(params DisplayedProduct[] products)
    {
        var displayed = document.QuerySelectorAll("main .product-selection > .product")
            .Select(element => new DisplayedProduct(
                Text(element, "h2"),
                Text(element, ".description"),
                Text(element, ".price")))
            .ToArray();

        static IOrderedEnumerable<DisplayedProduct> Ordered(IEnumerable<DisplayedProduct> items) =>
            items.OrderBy(item => item.Name, StringComparer.Ordinal)
                .ThenBy(item => item.Description, StringComparer.Ordinal)
                .ThenBy(item => item.Price, StringComparer.Ordinal);

        Assert.Equal(
            Ordered(products.Select(product => new DisplayedProduct(product.Name, product.Description, product.Price))),
            Ordered(displayed));
        return Task.CompletedTask;
    }

    public Task ShowsEmpty(string message)
    {
        var main = Assert.IsAssignableFrom<IElement>(document.QuerySelector("main"));
        Assert.Empty(main.QuerySelectorAll(".product-selection > .product"));
        Assert.Contains(main.QuerySelectorAll("p"), element => element.TextContent.Trim() == message);
        return Task.CompletedTask;
    }

    public Task ShowsNoEmptyMessage()
    {
        var main = Assert.IsAssignableFrom<IElement>(document.QuerySelector("main"));
        Assert.DoesNotContain(main.QuerySelectorAll("p"), element => element.TextContent.Trim().StartsWith("No ", StringComparison.Ordinal));
        return Task.CompletedTask;
    }

    public Task ShowsBasketLines(params BasketLineShown[] expected)
    {
        var lines = BasketPanel().QuerySelectorAll(".basket-line")
            .Select(element => new BasketLineShown(Text(element, ".name"), Text(element, ".price")));
        Assert.Equal(expected, lines);
        return Task.CompletedTask;
    }

    public Task ShowsBasketTotal(string expected)
    {
        Assert.Equal(expected, Text(BasketPanel(), ".basket-total"));
        return Task.CompletedTask;
    }

    private IElement BasketPanel() => Assert.IsAssignableFrom<IElement>(document.QuerySelector("main .basket"));

    public void ShowsExpiryDate(string name, DateOnly expected)
    {
        var dates = _datePattern.Matches(Product(name).TextContent);
        var date = Assert.Single(dates);
        Assert.Equal(expected.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture), date.Value);
    }

    public void ShowsGoingOffSoon(string name)
    {
        var text = Product(name).TextContent;
        Assert.Contains("Going off soon", text);
        Assert.DoesNotContain("Expired", text);
    }

    public void ShowsExpired(string name)
    {
        var text = Product(name).TextContent;
        Assert.Contains("Expired", text);
        Assert.DoesNotContain("Going off soon", text);
    }

    public void ShowsNoExpiryStatus(string name)
    {
        var text = Product(name).TextContent;
        Assert.DoesNotContain("Going off soon", text);
        Assert.DoesNotContain("Expired", text);
    }

    public void ShowsNoExpiryFor(string name)
    {
        var text = Product(name).TextContent;
        Assert.Empty(_datePattern.Matches(text));
        Assert.DoesNotContain("Going off soon", text);
        Assert.DoesNotContain("Expired", text);
    }

    public void ShowsNoExpiryInBasket()
    {
        var text = BasketPanel().TextContent;
        Assert.Empty(_datePattern.Matches(text));
        Assert.DoesNotContain("Going off soon", text);
        Assert.DoesNotContain("Expired", text);
    }

    public Task ShowsEmptyBasket()
    {
        var basket = Assert.IsAssignableFrom<IElement>(document.QuerySelector("main .basket"));
        Assert.Contains(basket.QuerySelectorAll("p"), element => element.TextContent.Trim() == "Your basket is empty");
        Assert.Empty(basket.QuerySelectorAll(".basket-line"));
        Assert.Null(basket.QuerySelector(".basket-total"));
        return Task.CompletedTask;
    }

    private static string Text(IElement element, string selector) =>
        Assert.IsAssignableFrom<IElement>(element.QuerySelector(selector)).TextContent.Trim();

    private IElement Product(string name) =>
        Assert.Single(document.QuerySelectorAll("main .product-selection > .product"),
            element => Text(element, "h2") == name);
}
