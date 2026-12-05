namespace BlindSpend.Api.Contracts;

// Exact spending of one month, for the dashboard (the user's own figures, never sent to the AI).
public record SpendingResponse(string Month, decimal TotalSpent, IReadOnlyList<SpendingLine> Lines);
