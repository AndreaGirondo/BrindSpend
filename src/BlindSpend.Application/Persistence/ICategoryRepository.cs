namespace BlindSpend.Application.Persistence;

// Implemented with EF Core in Infrastructure.
public interface ICategoryRepository
{
    Task<bool> ExistsAsync(Guid categoryId, CancellationToken cancellationToken);
}
