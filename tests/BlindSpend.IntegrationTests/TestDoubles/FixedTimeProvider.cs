namespace BlindSpend.IntegrationTests.TestDoubles;

// TimeProvider frozen at a given instant, so tests control "now".
public sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => utcNow;

    public static FixedTimeProvider On(DateOnly day) =>
        new(new DateTimeOffset(day.ToDateTime(new TimeOnly(10, 0)), TimeSpan.Zero));
}
