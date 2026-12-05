using BlindSpend.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlindSpend.Infrastructure.Persistence;

// SUM computed by PostgreSQL: individual transactions never leave the database for these questions.
public class BudgetQueries(AppDbContext context) : IBudgetQueries
{
    public async Task<decimal> GetSpendingAsync(
        IReadOnlyCollection<Guid> categoryIds, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var expenses = await context.Transactions
            .Where(t => t.CategoryId != null && categoryIds.Contains(t.CategoryId.Value)
                && t.BookingDate >= from && t.BookingDate <= to
                && t.Amount < 0)
            .SumAsync(t => t.Amount, cancellationToken);

        return -expenses; // expenses are negative amounts: spending is reported as a positive number
    }

    public async Task<IReadOnlyList<CategorySpending>> GetSpendingByCategoryAsync(
        DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var rows = await context.Transactions
            .Where(t => t.BookingDate >= from && t.BookingDate <= to && t.Amount < 0)
            .GroupBy(t => t.CategoryId)
            .Select(g => new { CategoryId = g.Key, Total = -g.Sum(t => t.Amount) })
            .OrderByDescending(r => r.Total)
            .ToListAsync(cancellationToken);

        return rows.Select(r => new CategorySpending(r.CategoryId, r.Total)).ToList();
    }

    public Task<decimal> GetNetAmountAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken) =>
        context.Transactions
            .Where(t => t.BookingDate >= from && t.BookingDate <= to)
            .SumAsync(t => t.Amount, cancellationToken);
}
