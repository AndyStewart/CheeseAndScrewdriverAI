namespace CheeseAndScrewdriver.ProductBrowsing;

public sealed class Cheese : Product
{
    private Cheese(int id, string name, string description, decimal price, DateOnly expiryDate)
        : base(id, name, description, price)
    {
        ExpiryDate = expiryDate;
    }

    public DateOnly ExpiryDate { get; private set; }

    public static Cheese OfferForSale(int id, string name, string description, decimal price, DateOnly expiryDate) =>
        new(id, name, description, price, expiryDate);

    public CheeseExpiryStatus ExpiryStatusOn(DateOnly today)
    {
        var daysUntilExpiry = ExpiryDate.DayNumber - today.DayNumber;
        if (daysUntilExpiry < 0)
        {
            return CheeseExpiryStatus.Expired;
        }

        return daysUntilExpiry <= 3 ? CheeseExpiryStatus.GoingOffSoon : CheeseExpiryStatus.NotExpiringSoon;
    }
}
