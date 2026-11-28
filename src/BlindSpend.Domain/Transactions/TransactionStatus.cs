namespace BlindSpend.Domain.Transactions;

// Booking state reported by the bank.
// No "Cancelled" value: a cancelled pending transaction is removed.
// Values are persisted: never renumber them.
public enum TransactionStatus
{
    Pending = 0, // not final yet, may change or disappear
    Booked = 1,  // final, on the statement
}
