using BlindSpend.Domain.Categories;

namespace BlindSpend.Application.Persistence;

// Implemented with EF Core in Infrastructure. Changes are saved by IUnitOfWork.
public interface ICategoryRuleRepository
{
    // Patterns are unique and stored uppercase.
    Task<CategoryRule?> GetByPatternAsync(string pattern, CancellationToken cancellationToken);

    void Add(CategoryRule rule);
}
