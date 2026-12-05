namespace BlindSpend.Api.Contracts;

// CategoryId and CategoryName are null for spending not categorised yet.
public record SpendingLine(Guid? CategoryId, string? CategoryName, decimal Total);
