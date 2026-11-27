namespace CheeseAndScrewdriver.ProductBrowsing.Contracts;

public sealed record ProductSummary(
    int Id,
    string Name,
    string Description,
    decimal Price,
    DateOnly? ExpiryDate,
    CheeseExpiryStatus? ExpiryStatus);
