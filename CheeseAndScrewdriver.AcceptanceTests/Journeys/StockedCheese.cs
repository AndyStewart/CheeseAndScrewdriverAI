namespace CheeseAndScrewdriver.AcceptanceTests.Journeys;

public record StockedCheese(string Name, string Description, decimal Price)
    : StockedProduct(Name, Description, Price);
