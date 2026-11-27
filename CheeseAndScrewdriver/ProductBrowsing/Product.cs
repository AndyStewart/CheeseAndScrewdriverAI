namespace CheeseAndScrewdriver.ProductBrowsing;

public sealed class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public decimal Price { get; set; }
    public ProductCategory Category { get; set; }
    public DateOnly? ExpiryDate { get; set; }
}
