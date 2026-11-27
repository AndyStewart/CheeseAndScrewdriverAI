using CheeseAndScrewdriver.ProductBrowsing;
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

    public TestProductRepository Repository { get; } = new();
    public HttpClient Client { get; }
    public IServiceProvider Services => _application.Services;

    public StoreHost()
    {
        var repository = Repository;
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
