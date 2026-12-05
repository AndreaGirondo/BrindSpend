namespace BlindSpend.Api.Contracts;

// A transaction as shown to its owner in the web app. Never sent to the AI.
public record TransactionDto(
    Guid Id,
    DateOnly BookingDate,
    decimal Amount,
    string Currency,
    string RawLabel,
    string? Merchant,
    string Status,
    Guid? CategoryId,
    string? CategoryName,
    string? CategorySource);
