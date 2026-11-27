namespace CheeseAndScrewdriver.CheeseBrowsing;

public sealed class Cheese
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public decimal Price { get; set; }
}
