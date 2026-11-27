using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using CheeseAndScrewdriver.ProductBrowsing;

namespace CheeseAndScrewdriver.AcceptanceTests;

public record StockedProduct(string Name, string Description, decimal Price);

public record DisplayedProduct(string Name, string Description, string Price);

public record StockedCheese(string Name, string Description, decimal Price)
    : StockedProduct(Name, Description, Price);

public record StockedScrewdriver(string Name, string Description, decimal Price)
    : StockedProduct(Name, Description, Price);

public record DisplayedCheese(string Name, string Description, string Price)
    : DisplayedProduct(Name, Description, Price);

public record DisplayedScrewdriver(string Name, string Description, string Price)
    : DisplayedProduct(Name, Description, Price);

public sealed class BrowsingJourney(StoreHost host)
{
    public Stock Stock { get; } = new(host.Repository);
    public Visitor Visitor { get; } = new(host.Client);
}

public sealed class TestProductRepository : IProductRepository
{
    public IReadOnlyList<Product> Products { get; set; } = [];

    public Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(Products);
}

public sealed class Stock(TestProductRepository repository)
{
    public Task Cheeses(params StockedCheese[] cheeses)
    {
        SetCategory(ProductCategory.Cheese, cheeses.Select(cheese => new Product
        {
            Name = cheese.Name,
            Description = cheese.Description,
            Price = cheese.Price,
            Category = ProductCategory.Cheese
        }));
        return Task.CompletedTask;
    }

    public Task NoCheeses() => Cheeses();

    public Task Screwdrivers(params StockedScrewdriver[] screwdrivers)
    {
        SetCategory(ProductCategory.Screwdriver, screwdrivers.Select(screwdriver => new Product
        {
            Name = screwdriver.Name,
            Description = screwdriver.Description,
            Price = screwdriver.Price,
            Category = ProductCategory.Screwdriver
        }));
        return Task.CompletedTask;
    }

    public Task NoScrewdrivers() => Screwdrivers();

    private void SetCategory(ProductCategory category, IEnumerable<Product> products)
    {
        var all = repository.Products
            .Where(product => product.Category != category)
            .Concat(products)
            .ToArray();
        for (var i = 0; i < all.Length; i++)
        {
            all[i].Id = i + 1;
        }
        repository.Products = all;
    }
}

public sealed class Visitor(HttpClient client)
{
    public async Task<ProductSelection> BrowseProducts()
    {
        using var response = await client.GetAsync("/");
        response.EnsureSuccessStatusCode();
        var document = await new HtmlParser().ParseDocumentAsync(await response.Content.ReadAsStringAsync());
        return new ProductSelection(document);
    }
}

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
