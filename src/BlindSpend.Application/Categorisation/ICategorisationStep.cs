using BlindSpend.Domain.Categories;
using BlindSpend.Domain.Transactions;

namespace BlindSpend.Application.Categorisation;

// One level of the categorisation chain. Returns null when it cannot decide: the next level tries.
public interface ICategorisationStep
{
    CategorySource Source { get; }

    Guid? FindCategory(Transaction transaction, CategorisationData data);
}
