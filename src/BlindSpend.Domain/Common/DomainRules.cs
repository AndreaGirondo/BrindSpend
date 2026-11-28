namespace BlindSpend.Domain.Common;

// Validation rules shared by several entities.
internal static class DomainRules
{
    // ISO 4217: three uppercase ASCII letters, e.g. "EUR".
    public static bool IsValidCurrency(string? currency) =>
        currency is { Length: 3 } && currency.All(char.IsAsciiLetterUpper);

    // Merchant category code: exactly four digits, e.g. "5411".
    public static bool IsValidMcc(string? mcc) =>
        mcc is { Length: 4 } && mcc.All(char.IsAsciiDigit);
}
