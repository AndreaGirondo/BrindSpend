using BlindSpend.Application.Persistence;

namespace BlindSpend.Infrastructure.Persistence;

// Repositories share the scoped AppDbContext, so one SaveChanges commits all their changes
// in a single database transaction.
public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
