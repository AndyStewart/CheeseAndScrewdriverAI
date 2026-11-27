namespace CheeseAndScrewdriver.Shopping;

public interface IBasket
{
    Task AddAsync(int productId, CancellationToken cancellationToken = default);

    Task<BasketContents> ViewAsync(CancellationToken cancellationToken = default);
}

public sealed record BasketLine(string Name, decimal Price);

public sealed record BasketContents(IReadOnlyList<BasketLine> Lines)
{
    public decimal Total => Lines.Sum(line => line.Price);
}
