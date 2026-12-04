using BlindSpend.Application.Persistence;
using BlindSpend.Domain.Categories;
using Microsoft.EntityFrameworkCore;

namespace BlindSpend.Infrastructure.Persistence.Repositories;

public class CategoryRuleRepository(AppDbContext context) : ICategoryRuleRepository
{
    // Patterns are stored uppercase: normalise the lookup the same way.
    public Task<CategoryRule?> GetByPatternAsync(string pattern, CancellationToken cancellationToken)
    {
        var normalised = pattern.Trim().ToUpperInvariant();
        return context.CategoryRules.FirstOrDefaultAsync(r => r.Pattern == normalised, cancellationToken);
    }

    // Tracked only: saved by IUnitOfWork.
    public void Add(CategoryRule rule) => context.CategoryRules.Add(rule);
}
