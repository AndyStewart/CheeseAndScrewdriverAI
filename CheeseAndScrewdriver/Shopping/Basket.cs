using CheeseAndScrewdriver.ProductBrowsing;
using CheeseAndScrewdriver.Shopping.Contracts;

namespace CheeseAndScrewdriver.Shopping;

public sealed class Basket(IProductRepository products) : IBasket
{
    private readonly List<BasketLine> _lines = [];

    public async Task AddAsync(int productId, CancellationToken cancellationToken = default)
    {
        var product = (await products.GetAllAsync(cancellationToken)).Single(p => p.Id == productId);
        _lines.Add(new BasketLine(product.Name, product.Price));
    }

    public Task<BasketContents> ViewAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(new BasketContents(_lines.ToArray()));
}
