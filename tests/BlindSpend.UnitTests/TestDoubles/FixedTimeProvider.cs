namespace BlindSpend.UnitTests.TestDoubles;

// TimeProvider frozen at a given instant, so tests control "now".
public sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => utcNow;
}
