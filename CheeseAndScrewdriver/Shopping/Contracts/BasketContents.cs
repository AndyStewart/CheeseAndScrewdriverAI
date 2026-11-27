namespace CheeseAndScrewdriver.Shopping.Contracts;

public sealed record BasketContents(IReadOnlyList<BasketLine> Lines)
{
    public decimal Total => Lines.Sum(line => line.Price);
}
