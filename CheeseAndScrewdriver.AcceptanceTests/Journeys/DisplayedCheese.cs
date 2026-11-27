namespace CheeseAndScrewdriver.AcceptanceTests.Journeys;

public record DisplayedCheese(string Name, string Description, string Price)
    : DisplayedProduct(Name, Description, Price);
