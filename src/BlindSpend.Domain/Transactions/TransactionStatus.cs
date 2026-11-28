namespace BlindSpend.Domain.Transactions;

/// Booking state of a transaction as reported by the bank.
/// A pending transaction cancelled by the bank is removed, not flagged:
/// there is intentionally no "Cancelled" value.
/// Values are explicit because they are persisted; never renumber them.
public enum TransactionStatus
{
    /// Recorded by the bank but not final yet: the amount may still change
    /// and the transaction may disappear if cancelled.
    Pending = 0,

    /// Final and posted to the account statement.
    Booked = 1,
}
