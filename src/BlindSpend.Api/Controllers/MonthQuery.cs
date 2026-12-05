using BlindSpend.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace BlindSpend.Api.Controllers;

// Reads the optional "month" query parameter (yyyy-MM). Missing = the current month.
internal static class MonthQuery
{
    public static bool TryResolve(string? month, TimeProvider timeProvider, out MonthPeriod period, out ValidationProblemDetails? problem)
    {
        problem = null;

        if (string.IsNullOrWhiteSpace(month))
        {
            period = MonthPeriod.Containing(DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime));
            return true;
        }

        if (MonthPeriod.TryParse(month, out period))
        {
            return true;
        }

        problem = new ValidationProblemDetails(new Dictionary<string, string[]>
        {
            ["month"] = ["Month must be formatted yyyy-MM, e.g. 2026-11."],
        });
        return false;
    }
}
