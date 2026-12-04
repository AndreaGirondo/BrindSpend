namespace BlindSpend.Api.Contracts;

// Response of PUT /api/transactions/{id}/category. Counts only: never a label or a pattern.
public record SetCategoryResponse(bool RuleCreated, int OtherTransactionsCategorised);
