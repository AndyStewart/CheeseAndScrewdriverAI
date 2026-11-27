using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using CheeseAndScrewdriver.ProductBrowsing;
using CheeseAndScrewdriver.Web.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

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

public sealed class BrowsingJourney : IDisposable
{
    private readonly WebApplicationFactory<Program> _application;
    private readonly HttpClient _client;

    public Stock Stock { get; }
    public Visitor Visitor { get; }

    public BrowsingJourney()
    {
        var repository = new TestProductRepository();
        Stock = new Stock(repository);
        _application = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:store", "Server=unused;Database=unused;User Id=unused;Password=unused;TrustServerCertificate=True");
            builder.ConfigureServices(services =>
            {
                services.Replace(ServiceDescriptor.Scoped<IProductRepository>(_ => repository));
                var initializer = services.Single(service =>
                    service.ServiceType == typeof(IHostedService) &&
                    service.ImplementationType == typeof(DatabaseInitializer));
                services.Remove(initializer);
            });
        });
        _client = _application.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });
        Visitor = new Visitor(_client);
    }

    public void Dispose()
    {
        _client.Dispose();
        _application.Dispose();
    }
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

    private void SetCategory(ProductCategory category, IEnumerable<Product> products) =>
        repository.Products = repository.Products
            .Where(product => product.Category != category)
            .Concat(products)
            .ToArray();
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

    private static string Text(IElement element, string selector) =>
        Assert.IsAssignableFrom<IElement>(element.QuerySelector(selector)).TextContent.Trim();
}
