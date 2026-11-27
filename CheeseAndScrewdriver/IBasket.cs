using CheeseAndScrewdriver.Shopping;

namespace CheeseAndScrewdriver;

public interface IBasket
{
    Task AddAsync(int productId, CancellationToken cancellationToken = default);

    Task<BasketContentsDto> ViewAsync(CancellationToken cancellationToken = default);
}
