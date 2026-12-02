using BlindSpend.Application.Persistence;

namespace BlindSpend.Application.Categorisation;

// Runs the categorisation chain on every uncategorised transaction: the first level that answers wins.
// ML.NET and the AI model will be added as levels 4 and 5.
public class CategorisationService(
    ITransactionRepository transactions,
    ICategorisationDataRepository categorisationData,
    IUnitOfWork unitOfWork)
{
    // Order is the business rule: aggregator -> MCC -> user rules.
    private static readonly IReadOnlyList<ICategorisationStep> Chain =
    [
        new ProviderCategoryStep(),
        new MccStep(),
        new RuleStep(),
    ];

    public async Task<CategorisationResult> CategoriseAsync(CancellationToken cancellationToken)
    {
        var data = await categorisationData.LoadAsync(cancellationToken);
        var uncategorised = await transactions.GetUncategorisedAsync(cancellationToken);

        var categorised = 0;
        foreach (var transaction in uncategorised)
        {
            foreach (var step in Chain)
            {
                var categoryId = step.FindCategory(transaction, data);
                if (categoryId is not null)
                {
                    transaction.AssignCategory(categoryId.Value, step.Source);
                    categorised++;
                    break;
                }
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CategorisationResult(categorised, uncategorised.Count - categorised);
    }
}
