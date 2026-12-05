namespace BlindSpend.Application.Assistant;

// Exact income minus expenses: rounded by PrivacyFilter before the AI sees it.
public sealed record MarginResult(string Period, decimal Margin) : BudgetResult;
