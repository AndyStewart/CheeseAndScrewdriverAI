using CheeseAndScrewdriver.Shopping;
using CheeseAndScrewdriver.ProductBrowsing;
using CheeseAndScrewdriver.ProductBrowsing.Contracts;
using CheeseAndScrewdriver.Shopping.Contracts;
using CheeseAndScrewdriver.Web.Components;
using CheeseAndScrewdriver.Web.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddDbContextFactory<StoreDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("store")
        ?? throw new InvalidOperationException("Connection string 'store' is not configured.")));
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductSelection, ProductSelection>();
builder.Services.AddScoped<IBasket, Basket>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddHostedService<DatabaseInitializer>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

public partial class Program;
