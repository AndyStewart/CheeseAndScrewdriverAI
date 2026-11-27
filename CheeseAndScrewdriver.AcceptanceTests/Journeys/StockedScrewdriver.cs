namespace CheeseAndScrewdriver.AcceptanceTests.Journeys;

public record StockedScrewdriver(string Name, string Description, decimal Price)
    : StockedProduct(Name, Description, Price);
