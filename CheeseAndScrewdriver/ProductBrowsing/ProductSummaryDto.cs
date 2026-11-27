namespace CheeseAndScrewdriver.ProductBrowsing;

public sealed record ProductSummaryDto(
    int Id,
    string Name,
    string Description,
    decimal Price,
    DateOnly? ExpiryDate,
    CheeseExpiryStatus? ExpiryStatus);
