namespace CheeseAndScrewdriver.AcceptanceTests;

public record StockedCheese(string Name, string Description, decimal Price);

public record DisplayedCheese(string Name, string Description, string Price);

public class Stock
{
    public Task Cheeses(params StockedCheese[] cheeses) =>
        throw new NotImplementedException("Connect stock setup to the cheese repository.");

    public Task NoCheeses() =>
        throw new NotImplementedException("Connect empty stock setup to the cheese repository.");
}

public class Visitor
{
    public Task<CheeseSelection> BrowseCheeses() =>
        throw new NotImplementedException("Connect the unsigned-in visitor journey to the application.");
}

public class CheeseSelection
{
    public Task ShowsExactly(params DisplayedCheese[] cheeses) =>
        throw new NotImplementedException("Connect selection assertions to the visitor-visible application.");

    public Task ShowsEmpty(string message) =>
        throw new NotImplementedException("Connect empty-selection assertions to the visitor-visible application.");
}
