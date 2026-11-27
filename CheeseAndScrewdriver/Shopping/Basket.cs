using CheeseAndScrewdriver.ProductBrowsing;

namespace CheeseAndScrewdriver.Shopping;

public sealed class Basket(IProductRepository products) : IBasket
{
    private readonly List<BasketLineDto> _lines = [];

    public async Task AddAsync(int productId, CancellationToken cancellationToken = default)
    {
        var product = (await products.GetAllAsync(cancellationToken)).Single(p => p.Id == productId);
        _lines.Add(new BasketLineDto(product.Name, product.Price));
    }

    public Task<BasketContentsDto> ViewAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(new BasketContentsDto(_lines.ToArray()));
}
