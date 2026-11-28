using System.Text.RegularExpressions;
using BlindSpend.Domain.Common;

namespace BlindSpend.Domain.Accounts;

// A bank account. Only a masked IBAN is ever stored, never the full one.
public partial class Account
{
    public Guid Id { get; private set; }

    // (Provider, ExternalId) is unique: used to deduplicate on sync.
    public string Provider { get; private set; }
    public string ExternalId { get; private set; }

    public string Name { get; private set; }
    public string IbanMasked { get; private set; } // e.g. "FR76 •••• 1234"
    public string Currency { get; private set; }   // ISO 4217

    public Account(string provider, string externalId, string name, string ibanMasked, string currency)
    {
        // Error messages never contain the received value: it could be a full IBAN.
        ArgumentException.ThrowIfNullOrWhiteSpace(provider);
        ArgumentException.ThrowIfNullOrWhiteSpace(externalId);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        if (ibanMasked is null || !MaskedIbanRegex().IsMatch(ibanMasked))
        {
            throw new ArgumentException("IBAN must be masked, e.g. \"FR76 •••• 1234\".", nameof(ibanMasked));
        }

        if (!DomainRules.IsValidCurrency(currency))
        {
            throw new ArgumentException("Currency must be a three-letter uppercase ISO 4217 code.", nameof(currency));
        }

        Id = Guid.CreateVersion7();
        Provider = provider;
        ExternalId = externalId;
        Name = name;
        IbanMasked = ibanMasked;
        Currency = currency;
    }

    // Turns a full IBAN into "CCkk •••• last4". Used by providers before creating an Account.
    public static string MaskIban(string iban)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(iban);

        var compact = iban.Replace(" ", "").ToUpperInvariant();

        if (!FullIbanRegex().IsMatch(compact))
        {
            throw new ArgumentException("IBAN format is invalid.", nameof(iban));
        }

        return $"{compact[..4]} •••• {compact[^4..]}";
    }

    // Source-generated regexes: compiled at build time, no runtime cost.
    [GeneratedRegex("^[A-Z]{2}[0-9]{2} •••• [A-Z0-9]{4}$")]
    private static partial Regex MaskedIbanRegex();

    // Country code + check digits + 11 to 30 characters: 15 to 34 in total.
    [GeneratedRegex("^[A-Z]{2}[0-9]{2}[A-Z0-9]{11,30}$")]
    private static partial Regex FullIbanRegex();
}
