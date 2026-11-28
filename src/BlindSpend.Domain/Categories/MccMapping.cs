using BlindSpend.Domain.Common;

namespace BlindSpend.Domain.Categories;

// Maps a merchant category code to a category. The MCC itself is the key: no Id.
public class MccMapping
{
    public string Mcc { get; private set; }
    public Guid CategoryId { get; private set; }

    public MccMapping(string mcc, Guid categoryId)
    {
        if (!DomainRules.IsValidMcc(mcc))
        {
            throw new ArgumentException("MCC must be exactly four digits.", nameof(mcc));
        }

        if (categoryId == Guid.Empty)
        {
            throw new ArgumentException("Category id is required.", nameof(categoryId));
        }

        Mcc = mcc;
        CategoryId = categoryId;
    }
}
