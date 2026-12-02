namespace BlindSpend.Application.Persistence;

// Saves every pending change from the repositories in one database transaction.
public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
