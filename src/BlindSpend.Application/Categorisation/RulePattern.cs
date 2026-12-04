using System.Text.RegularExpressions;

namespace BlindSpend.Application.Categorisation;

// Builds the pattern of the rule created when the user corrects a category:
// the stable part of the label, so the rule also matches the same merchant on other days.
public static partial class RulePattern
{
    // Bank prefixes shared by unrelated transactions: a rule must never match on them alone.
    private static readonly string[] Prefixes = ["PRLV SEPA ", "VIR SEPA ", "PRLV ", "VIR ", "CB "];

    public const int MinLength = 3;

    // Returns null when nothing specific enough is left (e.g. "CB 20/11").
    public static string? From(string rawLabel, string? merchant)
    {
        ArgumentNullException.ThrowIfNull(rawLabel);

        var candidate = string.IsNullOrWhiteSpace(merchant) ? StripLabel(rawLabel) : merchant;
        var pattern = Spaces().Replace(candidate.Trim(), " ").ToUpperInvariant();

        return pattern.Length >= MinLength ? pattern : null;
    }

    private static string StripLabel(string rawLabel)
    {
        // Trailing space added so a label made of the prefix alone ("PRLV SEPA") is stripped too.
        var label = Spaces().Replace(rawLabel.Trim().ToUpperInvariant(), " ") + " ";

        var prefix = Prefixes.FirstOrDefault(p => label.StartsWith(p, StringComparison.Ordinal));
        if (prefix is not null)
        {
            label = label[prefix.Length..];
        }

        return TrailingDate().Replace(label.Trim(), ""); // card labels end with the payment date
    }

    [GeneratedRegex(@"(^|\s+)\d{2}/\d{2}(/\d{2,4})?$")]
    private static partial Regex TrailingDate();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Spaces();
}
