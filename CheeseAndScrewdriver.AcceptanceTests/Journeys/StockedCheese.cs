namespace CheeseAndScrewdriver.AcceptanceTests.Journeys;

public record StockedCheese(string Name, string Description, decimal Price, DateOnly? ExpiryDate = null)
    : StockedProduct(Name, Description, Price);
