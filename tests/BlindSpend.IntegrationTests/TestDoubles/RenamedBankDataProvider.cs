using BlindSpend.Application.BankData;

namespace BlindSpend.IntegrationTests.TestDoubles;

// Wraps a provider under a unique name, so tests sharing one database never see each other's data
// (accounts and transactions are unique per provider).
public sealed class RenamedBankDataProvider(IBankDataProvider inner, string name) : IBankDataProvider
{
    public string Name => name;

    public Task<IReadOnlyList<ProviderAccount>> GetAccountsAsync(CancellationToken cancellationToken) =>
        inner.GetAccountsAsync(cancellationToken);

    public Task<IReadOnlyList<ProviderTransaction>> GetTransactionsAsync(
        string accountExternalId, DateOnly from, DateOnly to, CancellationToken cancellationToken) =>
        inner.GetTransactionsAsync(accountExternalId, from, to, cancellationToken);
}
