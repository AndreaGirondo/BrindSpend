using BlindSpend.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlindSpend.Infrastructure.Persistence.Repositories;

public class CategoryRepository(AppDbContext context) : ICategoryRepository
{
    public Task<bool> ExistsAsync(Guid categoryId, CancellationToken cancellationToken) =>
        context.Categories.AnyAsync(c => c.Id == categoryId, cancellationToken);
}
