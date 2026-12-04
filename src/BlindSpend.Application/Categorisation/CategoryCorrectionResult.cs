namespace BlindSpend.Application.Categorisation;

// No label or pattern in here: the result can be logged or returned as is.
public record CategoryCorrectionResult(
    CorrectionOutcome Outcome,
    bool RuleCreated = false,
    int OtherTransactionsCategorised = 0)
{
    public static readonly CategoryCorrectionResult TransactionNotFound = new(CorrectionOutcome.TransactionNotFound);
    public static readonly CategoryCorrectionResult CategoryNotFound = new(CorrectionOutcome.CategoryNotFound);
}
