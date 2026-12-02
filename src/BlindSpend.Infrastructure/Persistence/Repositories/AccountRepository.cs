using BlindSpend.Application.Persistence;
using BlindSpend.Domain.Accounts;
using Microsoft.EntityFrameworkCore;

namespace BlindSpend.Infrastructure.Persistence.Repositories;

public class AccountRepository(AppDbContext context) : IAccountRepository
{
    public Task<Account?> GetByExternalIdAsync(string provider, string externalId, CancellationToken cancellationToken) =>
        context.Accounts.FirstOrDefaultAsync(a => a.Provider == provider && a.ExternalId == externalId, cancellationToken);

    // Tracked only: saved by IUnitOfWork.
    public void Add(Account account) => context.Accounts.Add(account);
}
