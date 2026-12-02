using BlindSpend.Domain.Categories;
using BlindSpend.Domain.Transactions;

namespace BlindSpend.Application.Categorisation;

// Level 1: the bank aggregator's category, when it matches one of our category names.
public sealed class ProviderCategoryStep : ICategorisationStep
{
    public CategorySource Source => CategorySource.Provider;

    public Guid? FindCategory(Transaction transaction, CategorisationData data)
    {
        var providerCategory = transaction.ProviderCategory?.Trim();
        if (string.IsNullOrEmpty(providerCategory))
        {
            return null;
        }

        return data.Categories
            .FirstOrDefault(c => string.Equals(c.Name, providerCategory, StringComparison.OrdinalIgnoreCase))
            ?.Id;
    }
}
