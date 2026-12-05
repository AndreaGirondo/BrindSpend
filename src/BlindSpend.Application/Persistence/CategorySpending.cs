namespace BlindSpend.Application.Persistence;

// Money spent in one category (null = not categorised yet), as a positive number.
public sealed record CategorySpending(Guid? CategoryId, decimal Total);
