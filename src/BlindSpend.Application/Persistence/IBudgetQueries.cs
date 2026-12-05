namespace BlindSpend.Application.Persistence;

// Aggregates computed by the database. Implemented with EF Core in Infrastructure.
public interface IBudgetQueries
{
    // Money spent (a positive number) in these categories between from and to, both inclusive.
    Task<decimal> GetSpendingAsync(
        IReadOnlyCollection<Guid> categoryIds, DateOnly from, DateOnly to, CancellationToken cancellationToken);

    // Income minus expenses between from and to, both inclusive.
    Task<decimal> GetNetAmountAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken);
}
