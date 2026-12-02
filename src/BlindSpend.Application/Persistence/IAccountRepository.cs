using BlindSpend.Domain.Accounts;

namespace BlindSpend.Application.Persistence;

// Implemented with EF Core in Infrastructure. Changes are saved by IUnitOfWork.
public interface IAccountRepository
{
    Task<Account?> GetByExternalIdAsync(string provider, string externalId, CancellationToken cancellationToken);

    void Add(Account account);
}
