using BlindSpend.Domain.Categories;
using BlindSpend.Domain.Transactions;

namespace BlindSpend.Application.Categorisation;

// Level 4: the local ML.NET classifier, trained on transactions whose category is already trusted.
// A guess below the confidence threshold is ignored: better uncategorised than wrong.
public sealed class MlStep(ICategoryClassifier classifier) : ICategorisationStep
{
    public const float MinConfidence = 0.7f;

    public CategorySource Source => CategorySource.ML;

    public Guid? FindCategory(Transaction transaction, CategorisationData data)
    {
        var prediction = classifier.Predict(transaction);

        return prediction is not null && prediction.Confidence >= MinConfidence
            ? prediction.CategoryId
            : null;
    }
}
