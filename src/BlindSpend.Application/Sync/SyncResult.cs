namespace BlindSpend.Application.Sync;

// Counts only: a sync result never carries transaction data (safe to log or return).
public record SyncResult(int AccountsAdded, int TransactionsAdded, int TransactionsBooked, int TransactionsRemoved);
