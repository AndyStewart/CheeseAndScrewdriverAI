using AngleSharp.Dom;
using CheeseAndScrewdriver.ProductBrowsing;

namespace CheeseAndScrewdriver.AcceptanceTests.Journeys;

public sealed class ProductSelection(IDocument document)
{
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
}
