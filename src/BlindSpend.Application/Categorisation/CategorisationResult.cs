namespace BlindSpend.Application.Categorisation;

// Counts only: safe to log or return.
public record CategorisationResult(int TransactionsCategorised, int StillUncategorised);
