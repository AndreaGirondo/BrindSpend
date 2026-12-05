using BlindSpend.Application.Categorisation;
using BlindSpend.Domain.Categories;

namespace BlindSpend.IntegrationTests.TestDoubles;

// Switches categorisation level 5 off, for tests about the other levels.
public sealed class NeverSuggestingAi : IAiCategorySuggester
{
    public Task<Guid?> SuggestCategoryAsync(
        string merchantName, IReadOnlyList<Category> categories, CancellationToken cancellationToken) =>
        Task.FromResult<Guid?>(null);
}
