using BlindSpend.Domain.Transactions;

namespace BlindSpend.Application.Categorisation;

// Local machine-learning classifier (ML.NET in Infrastructure). Runs in-process: no data leaves the server.
public interface ICategoryClassifier
{
    // Replaces the current model. With too few examples or a single category, the classifier stays untrained.
    void Train(IReadOnlyList<TrainingExample> examples);

    // Null when the classifier is not trained.
    CategoryPrediction? Predict(Transaction transaction);
}
