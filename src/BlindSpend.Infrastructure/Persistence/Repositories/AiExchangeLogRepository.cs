using BlindSpend.Application.Persistence;
using BlindSpend.Domain.AiExchanges;
using Microsoft.EntityFrameworkCore;

namespace BlindSpend.Infrastructure.Persistence.Repositories;

public class AiExchangeLogRepository(AppDbContext context) : IAiExchangeLogRepository
{
    // Tracked only: saved by IUnitOfWork.
    public void Add(AiExchangeLog log) => context.AiExchangeLogs.Add(log);

    public async Task<IReadOnlyList<AiExchangeLog>> GetLatestAsync(int count, CancellationToken cancellationToken) =>
        await context.AiExchangeLogs
            .AsNoTracking()
            .OrderByDescending(l => l.CreatedAt)
            .ThenByDescending(l => l.Id) // Guid v7: same order as creation
            .Take(count)
            .ToListAsync(cancellationToken);
}
