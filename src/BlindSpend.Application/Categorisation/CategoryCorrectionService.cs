using BlindSpend.Application.Persistence;
using BlindSpend.Domain.Categories;

namespace BlindSpend.Application.Categorisation;

// The user corrects a transaction's category:
// 1. the category becomes User, which is final;
// 2. a rule is created (or updated) from the label, so the same merchant is recognised next time;
// 3. the chain runs again, so similar uncategorised transactions benefit right away.
public class CategoryCorrectionService(
    ITransactionRepository transactions,
    ICategoryRepository categories,
    ICategoryRuleRepository rules,
    IUnitOfWork unitOfWork,
    CategorisationService categorisation)
{
    public async Task<CategoryCorrectionResult> CorrectAsync(
        Guid transactionId, Guid categoryId, CancellationToken cancellationToken)
    {
        var transaction = await transactions.GetByIdAsync(transactionId, cancellationToken);
        if (transaction is null)
        {
            return CategoryCorrectionResult.TransactionNotFound;
        }

        if (!await categories.ExistsAsync(categoryId, cancellationToken))
        {
            return CategoryCorrectionResult.CategoryNotFound;
        }

        transaction.SetUserCategory(categoryId);

        var ruleCreated = false;
        var pattern = RulePattern.From(transaction.RawLabel, transaction.Merchant);
        if (pattern is not null)
        {
            var existing = await rules.GetByPatternAsync(pattern, cancellationToken);
            if (existing is null)
            {
                rules.Add(new CategoryRule(pattern, categoryId));
                ruleCreated = true;
            }
            else
            {
                existing.ChangeCategory(categoryId);
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var rerun = await categorisation.CategoriseAsync(cancellationToken);

        return new CategoryCorrectionResult(CorrectionOutcome.Corrected, ruleCreated, rerun.TransactionsCategorised);
    }
}
