using BlindSpend.Domain.Categories;
using BlindSpend.Domain.Transactions;

namespace BlindSpend.Application.Categorisation;

// Level 2: the merchant category code of card payments, through the MccMapping table.
public sealed class MccStep : ICategorisationStep
{
    public CategorySource Source => CategorySource.Mcc;

    public Guid? FindCategory(Transaction transaction, CategorisationData data) =>
        transaction.Mcc is null
            ? null
            : data.MccMappings.FirstOrDefault(m => m.Mcc == transaction.Mcc)?.CategoryId;
}
