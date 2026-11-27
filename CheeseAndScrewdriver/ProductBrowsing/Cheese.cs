using CheeseAndScrewdriver.ProductBrowsing.Contracts;

namespace CheeseAndScrewdriver.ProductBrowsing;

public sealed class Cheese : Product
{
    public required DateOnly ExpiryDate { get; set; }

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
