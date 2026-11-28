namespace BlindSpend.Application.BankData;

// Source of bank data (Tink, Fake...). Implementations live in Infrastructure.
public interface IBankDataProvider
{
    // Stored as Transaction.Provider / Account.Provider, e.g. "Tink" or "Fake".
    string Name { get; }

    Task<IReadOnlyList<ProviderAccount>> GetAccountsAsync(CancellationToken cancellationToken);

    // Transactions booked between from and to, both inclusive.
    Task<IReadOnlyList<ProviderTransaction>> GetTransactionsAsync(
        string accountExternalId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken);
}
