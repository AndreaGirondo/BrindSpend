using BlindSpend.Domain.Transactions;

namespace BlindSpend.Application.Persistence;

// Implemented with EF Core in Infrastructure. Changes are saved by IUnitOfWork.
public interface ITransactionRepository
{
    // Transactions of one account booked between from and to, both inclusive.
    Task<IReadOnlyList<Transaction>> GetByAccountAsync(
        Guid accountId, DateOnly from, DateOnly to, CancellationToken cancellationToken);

    void Add(Transaction transaction);

    void Remove(Transaction transaction);
}
