using System.Globalization;

namespace BlindSpend.Application.Common;

// A calendar month, written "yyyy-MM" in the API and in the AI function calls.
public readonly record struct MonthPeriod(DateOnly From, DateOnly To)
{
    public const string Format = "yyyy-MM";

    public static bool TryParse(string? text, out MonthPeriod period)
    {
        if (DateOnly.TryParseExact(text?.Trim(), Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var first))
        {
            period = Containing(first);
            return true;
        }

        period = default;
        return false;
    }

    public static MonthPeriod Containing(DateOnly day)
    {
        var first = new DateOnly(day.Year, day.Month, 1);
        return new MonthPeriod(first, first.AddMonths(1).AddDays(-1));
    }

    public override string ToString() => From.ToString(Format, CultureInfo.InvariantCulture);
}
