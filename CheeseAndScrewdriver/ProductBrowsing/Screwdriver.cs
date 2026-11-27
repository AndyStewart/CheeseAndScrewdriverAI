namespace CheeseAndScrewdriver.ProductBrowsing;

public sealed class Screwdriver : Product
{
    private Screwdriver(int id, string name, string description, decimal price)
        : base(id, name, description, price)
    {
    }

    public static Screwdriver OfferForSale(int id, string name, string description, decimal price) =>
        new(id, name, description, price);
}
