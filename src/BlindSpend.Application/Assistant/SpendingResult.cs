namespace BlindSpend.Application.Assistant;

// Exact amount spent: rounded by PrivacyFilter before the AI sees it.
public sealed record SpendingResult(string Category, string Period, decimal Total) : BudgetResult;
