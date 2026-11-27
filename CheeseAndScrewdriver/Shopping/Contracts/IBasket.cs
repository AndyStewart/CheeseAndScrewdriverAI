namespace CheeseAndScrewdriver.Shopping.Contracts;

public interface IBasket
{
    Task AddAsync(int productId, CancellationToken cancellationToken = default);

    Task<BasketContents> ViewAsync(CancellationToken cancellationToken = default);
}
