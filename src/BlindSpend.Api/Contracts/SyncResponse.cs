namespace BlindSpend.Api.Contracts;

// Response of POST /api/sync. Counts only: never any transaction data.
public record SyncResponse(
    int AccountsAdded,
    int TransactionsAdded,
    int TransactionsBooked,
    int TransactionsRemoved,
    int TransactionsCategorised,
    int StillUncategorised);
