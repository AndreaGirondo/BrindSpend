using BlindSpend.Application.Categorisation;
using BlindSpend.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BlindSpend.Infrastructure.Persistence.Repositories;

public class CategorisationDataRepository(AppDbContext context) : ICategorisationDataRepository
{
    // Read-only reference data: no change tracking needed.
    public async Task<CategorisationData> LoadAsync(CancellationToken cancellationToken) =>
        new(
            await context.Categories.AsNoTracking().ToListAsync(cancellationToken),
            await context.MccMappings.AsNoTracking().ToListAsync(cancellationToken),
            await context.CategoryRules.AsNoTracking().ToListAsync(cancellationToken));
}
