namespace CheeseAndScrewdriver.AcceptanceTests.Journeys;

public sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => utcNow;
}
