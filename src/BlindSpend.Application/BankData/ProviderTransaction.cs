using BlindSpend.Domain.Transactions;

namespace BlindSpend.Application.BankData;

// Transaction as returned by a bank data provider, before it becomes a domain Transaction.
// RawLabel and Merchant are sensitive: never log them.
public record ProviderTransaction(
    string ExternalId,
    decimal Amount,
    string Currency,
    DateOnly BookingDate,
    DateOnly? ValueDate,
    string RawLabel,
    string? Merchant,
    string? Mcc,
    string? ProviderCategory,
    TransactionStatus Status);
