namespace CheeseAndScrewdriver.AcceptanceTests.Journeys;

public record StockedCheese(string Name, string Description, decimal Price, DateOnly ExpiryDate)
    : StockedProduct(Name, Description, Price)
{
    public StockedCheese(string name, string description, decimal price)
        : this(name, description, price, new DateOnly(2030, 2, 1))
    {
    }
}
