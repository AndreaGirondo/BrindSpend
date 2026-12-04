using BlindSpend.Application.Persistence;

namespace BlindSpend.Application.Categorisation;

// Runs the categorisation chain on every uncategorised transaction: the first level that answers wins.
// The AI model will be added as level 5.
public class CategorisationService(
    ITransactionRepository transactions,
    ICategorisationDataRepository categorisationData,
    ICategoryClassifier classifier,
    IUnitOfWork unitOfWork)
{
    // Order is the business rule: aggregator -> MCC -> user rules -> ML.NET.
    private readonly IReadOnlyList<ICategorisationStep> _chain =
    [
        new ProviderCategoryStep(),
        new MccStep(),
        new RuleStep(),
        new MlStep(classifier),
    ];

    public async Task<CategorisationResult> CategoriseAsync(CancellationToken cancellationToken)
    {
        var uncategorised = await transactions.GetUncategorisedAsync(cancellationToken);

        if (uncategorised.Count > 0)
        {
            var data = await categorisationData.LoadAsync(cancellationToken);

            // Retrained on every run, so the latest user corrections are taken into account.
            var trainingSet = await transactions.GetTrainingSetAsync(cancellationToken);
            classifier.Train(trainingSet.Select(TrainingExample.From).ToList());

            foreach (var transaction in uncategorised)
            {
                foreach (var step in _chain)
                {
                    var categoryId = step.FindCategory(transaction, data);
                    if (categoryId is not null)
                    {
                        transaction.AssignCategory(categoryId.Value, step.Source);
                        break;
                    }
                }
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var categorised = uncategorised.Count(t => t.CategorySource is not null);
        return new CategorisationResult(categorised, uncategorised.Count - categorised);
    }
}
