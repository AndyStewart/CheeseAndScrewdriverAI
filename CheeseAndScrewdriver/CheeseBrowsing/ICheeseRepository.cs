namespace CheeseAndScrewdriver.CheeseBrowsing;

public interface ICheeseRepository
{
    Task<IReadOnlyList<Cheese>> GetAllAsync(CancellationToken cancellationToken = default);
}
