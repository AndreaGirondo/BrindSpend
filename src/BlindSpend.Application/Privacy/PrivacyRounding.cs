namespace BlindSpend.Application.Privacy;

// Amounts are rounded before the AI sees them: the coarser the amount, the coarser the step.
// 312.40 -> 310, 47.60 -> 50, 1 098.27 -> 1 100. Exact figures never leave the server.
public static class PrivacyRounding
{
    public static decimal Round(decimal amount)
    {
        var magnitude = Math.Abs(amount);
        var step = magnitude switch
        {
            < 100m => 5m,
            < 1000m => 10m,
            _ => 50m,
        };

        var rounded = Math.Round(magnitude / step, MidpointRounding.AwayFromZero) * step;
        return amount < 0 ? -rounded : rounded;
    }
}
