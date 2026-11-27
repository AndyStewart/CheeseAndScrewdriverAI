namespace CheeseAndScrewdriver.AcceptanceTests.Journeys;

public sealed class BrowsingJourney(StoreHost host)
{
    public Stock Stock { get; } = new(host.Repository);
    public Visitor Visitor { get; } = new(host.Client);
}
