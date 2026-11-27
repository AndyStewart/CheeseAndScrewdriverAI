using CheeseAndScrewdriver.ProductBrowsing;
using CheeseAndScrewdriver.Shopping;
using CheeseAndScrewdriver.Shopping.Contracts;
using CheeseAndScrewdriver.Web.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace CheeseAndScrewdriver.AcceptanceTests.Journeys;

public sealed class StoreHost : IDisposable
{
    private readonly WebApplicationFactory<Program> _application;

    public static DateOnly Today { get; } = new(2030, 4, 1);
    public TestProductRepository Repository { get; } = new();
    public HttpClient Client { get; }
    public IServiceProvider Services => _application.Services;

    public StoreHost(DateTimeOffset? utcNow = null)
    {
        var repository = Repository;
        var clock = new FixedTimeProvider(utcNow ?? new DateTimeOffset(2030, 4, 1, 12, 0, 0, TimeSpan.Zero));
        _application = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:store", "Server=unused;Database=unused;User Id=unused;Password=unused;TrustServerCertificate=True");
            builder.ConfigureServices(services =>
            {
                services.Replace(ServiceDescriptor.Scoped<IProductRepository>(_ => repository));
                services.Replace(ServiceDescriptor.Singleton<TimeProvider>(clock));
                // One shared basket lets a test fill it before the page is requested.
                services.Replace(ServiceDescriptor.Singleton<IBasket>(new Basket(repository)));
                var initializer = services.Single(service =>
                    service.ServiceType == typeof(IHostedService) &&
                    service.ImplementationType == typeof(DatabaseInitializer));
                services.Remove(initializer);
            });
        });
        Client = _application.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });
    }

    public void Dispose()
    {
        Client.Dispose();
        _application.Dispose();
    }
}
