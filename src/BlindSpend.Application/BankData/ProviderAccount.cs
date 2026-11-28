namespace BlindSpend.Application.BankData;

// Account as returned by a bank data provider, before it becomes a domain Account.
// The IBAN is already masked: the full IBAN never leaves the provider.
public record ProviderAccount(
    string ExternalId,
    string Name,
    string IbanMasked,
    string Currency);
