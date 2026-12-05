using BlindSpend.Domain.Categories;

namespace BlindSpend.Application.Categorisation;

// Categorisation level 5 (last resort). Implemented by PrivacyFilter: the model receives
// the merchant name alone, never an amount, a date, a label or a link to a transaction.
public interface IAiCategorySuggester
{
    // Null when the model does not know, answers outside the list, or cannot be reached.
    Task<Guid?> SuggestCategoryAsync(
        string merchantName, IReadOnlyList<Category> categories, CancellationToken cancellationToken);
}
