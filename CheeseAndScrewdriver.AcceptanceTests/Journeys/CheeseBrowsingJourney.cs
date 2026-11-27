using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using CheeseAndScrewdriver.CheeseBrowsing;
using CheeseAndScrewdriver.Web.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace CheeseAndScrewdriver.AcceptanceTests;

public record StockedCheese(string Name, string Description, decimal Price);

public record DisplayedCheese(string Name, string Description, string Price);

public sealed class BrowsingJourney : IDisposable
{
    private readonly WebApplicationFactory<Program> _application;
    private readonly HttpClient _client;

    public Stock Stock { get; }
    public Visitor Visitor { get; }

    public BrowsingJourney()
    {
        var repository = new TestCheeseRepository();
        Stock = new Stock(repository);
        _application = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:store", "Server=unused;Database=unused;User Id=unused;Password=unused;TrustServerCertificate=True");
            builder.ConfigureServices(services =>
            {
                services.Replace(ServiceDescriptor.Scoped<ICheeseRepository>(_ => repository));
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

public sealed class TestCheeseRepository : ICheeseRepository
{
    public IReadOnlyList<Cheese> Cheeses { get; set; } = [];

    public Task<IReadOnlyList<Cheese>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(Cheeses);
}

public sealed class Stock(TestCheeseRepository repository)
{
    public Task Cheeses(params StockedCheese[] cheeses)
    {
        repository.Cheeses = cheeses.Select(cheese => new Cheese
        {
            Name = cheese.Name,
            Description = cheese.Description,
            Price = cheese.Price
        }).ToArray();
        return Task.CompletedTask;
    }

    public Task NoCheeses() => Cheeses();
}

public sealed class Visitor(HttpClient client)
{
    public async Task<CheeseSelection> BrowseCheeses()
    {
        using var response = await client.GetAsync("/");
        response.EnsureSuccessStatusCode();
        var document = await new HtmlParser().ParseDocumentAsync(await response.Content.ReadAsStringAsync());
        return new CheeseSelection(document);
    }
}

public sealed class CheeseSelection(IDocument document)
{
    public Task ShowsExactly(params DisplayedCheese[] cheeses)
    {
        var displayed = document.QuerySelectorAll("main .cheese-selection > .cheese")
            .Select(element => new DisplayedCheese(
                Text(element, "h2"),
                Text(element, ".description"),
                Text(element, ".price")))
            .ToArray();

        static IOrderedEnumerable<DisplayedCheese> Ordered(IEnumerable<DisplayedCheese> items) =>
            items.OrderBy(item => item.Name, StringComparer.Ordinal)
                .ThenBy(item => item.Description, StringComparer.Ordinal)
                .ThenBy(item => item.Price, StringComparer.Ordinal);

        Assert.Equal(Ordered(cheeses), Ordered(displayed));
        return Task.CompletedTask;
    }

    public Task ShowsEmpty(string message)
    {
        var main = Assert.IsAssignableFrom<IElement>(document.QuerySelector("main"));
        Assert.Empty(main.QuerySelectorAll(".cheese-selection > .cheese"));
        Assert.Contains(main.QuerySelectorAll("p"), element => element.TextContent.Trim() == message);
        return Task.CompletedTask;
    }

    private static string Text(IElement element, string selector) =>
        Assert.IsAssignableFrom<IElement>(element.QuerySelector(selector)).TextContent.Trim();
}
