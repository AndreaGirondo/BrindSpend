using BlindSpend.Application.Categorisation;
using BlindSpend.Domain.Transactions;

namespace BlindSpend.IntegrationTests.TestDoubles;

// Switches level 4 off. The shared test database holds other tests' corrections, which a real model
// would learn from: tests about levels 1-3 and corrections must not depend on that.
public sealed class NeverPredictingClassifier : ICategoryClassifier
{
    public void Train(IReadOnlyList<TrainingExample> examples)
    {
    }

    public CategoryPrediction? Predict(Transaction transaction) => null;
}
