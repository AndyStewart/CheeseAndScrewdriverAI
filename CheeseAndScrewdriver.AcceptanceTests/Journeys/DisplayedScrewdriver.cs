namespace CheeseAndScrewdriver.AcceptanceTests.Journeys;

public record DisplayedScrewdriver(string Name, string Description, string Price)
    : DisplayedProduct(Name, Description, Price);
