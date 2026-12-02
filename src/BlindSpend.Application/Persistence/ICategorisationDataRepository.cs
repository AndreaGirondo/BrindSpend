using BlindSpend.Application.Categorisation;

namespace BlindSpend.Application.Persistence;

// Implemented with EF Core in Infrastructure.
public interface ICategorisationDataRepository
{
    // Categories, MCC mappings and user rules, read-only.
    Task<CategorisationData> LoadAsync(CancellationToken cancellationToken);
}
