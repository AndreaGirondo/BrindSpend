using BlindSpend.Application.Persistence;
using BlindSpend.Domain.Transactions;
using Microsoft.EntityFrameworkCore;

namespace BlindSpend.Infrastructure.Persistence.Repositories;

public class TransactionRepository(AppDbContext context) : ITransactionRepository
{
    public async Task<IReadOnlyList<Transaction>> GetByAccountAsync(
        Guid accountId, DateOnly from, DateOnly to, CancellationToken cancellationToken) =>
        await context.Transactions
            .Where(t => t.AccountId == accountId && t.BookingDate >= from && t.BookingDate <= to)
            .OrderBy(t => t.BookingDate)
            .ToListAsync(cancellationToken);

    public Task<Transaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        context.Transactions.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Transaction>> GetUncategorisedAsync(CancellationToken cancellationToken) =>
        await context.Transactions
            .Where(t => t.CategorySource == null)
            .OrderBy(t => t.BookingDate)
            .ToListAsync(cancellationToken);

    // Tracked only: saved by IUnitOfWork.
    public void Add(Transaction transaction) => context.Transactions.Add(transaction);

    public void Remove(Transaction transaction) => context.Transactions.Remove(transaction);
}
