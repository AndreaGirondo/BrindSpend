using BlindSpend.Domain.Transactions;

namespace BlindSpend.Application.Categorisation;

// One labelled example for the local classifier. Stays on the machine: never logged, never sent to the AI.
public sealed record TrainingExample(string RawLabel, string? Merchant, string? Mcc, Guid CategoryId)
{
    public static TrainingExample From(Transaction transaction) =>
        new(
            transaction.RawLabel,
            transaction.Merchant,
            transaction.Mcc,
            transaction.CategoryId ?? throw new ArgumentException("Only categorised transactions can be used for training.", nameof(transaction)));
}
