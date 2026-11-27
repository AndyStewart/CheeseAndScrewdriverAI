namespace CheeseAndScrewdriver.Shopping;

public sealed record BasketContentsDto(IReadOnlyList<BasketLineDto> Lines)
{
    public decimal Total => Lines.Sum(line => line.Price);
}
