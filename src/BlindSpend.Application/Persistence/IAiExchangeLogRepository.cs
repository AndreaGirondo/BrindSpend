using BlindSpend.Domain.AiExchanges;

namespace BlindSpend.Application.Persistence;

// Implemented with EF Core in Infrastructure. Changes are saved by IUnitOfWork.
public interface IAiExchangeLogRepository
{
    void Add(AiExchangeLog log);

    // Newest first.
    Task<IReadOnlyList<AiExchangeLog>> GetLatestAsync(int count, CancellationToken cancellationToken);
}
