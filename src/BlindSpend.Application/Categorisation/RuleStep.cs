using BlindSpend.Domain.Categories;
using BlindSpend.Domain.Transactions;

namespace BlindSpend.Application.Categorisation;

// Level 3: the user's rules matched against the raw label (e.g. "CARREFOUR" -> Groceries).
public sealed class RuleStep : ICategorisationStep
{
    public CategorySource Source => CategorySource.Rule;

    // When several rules match, the longest pattern is the most specific and wins
    // ("CARREFOUR BANQUE" beats "CARREFOUR"). Ties are broken alphabetically to stay deterministic.
    public Guid? FindCategory(Transaction transaction, CategorisationData data) =>
        data.Rules
            .Where(r => r.Matches(transaction.RawLabel))
            .OrderByDescending(r => r.Pattern.Length)
            .ThenBy(r => r.Pattern, StringComparer.Ordinal)
            .FirstOrDefault()
            ?.CategoryId;
}
