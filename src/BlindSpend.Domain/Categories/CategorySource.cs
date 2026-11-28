namespace BlindSpend.Domain.Categories;

/// Identifies which step of the categorisation chain assigned a transaction's category.
/// Values follow the chain order: the first step that answers wins.
/// Values are explicit because they are persisted; never renumber them.
public enum CategorySource
{
    /// Category supplied by the bank data aggregator.
    Provider = 0,

    /// Category derived from the merchant category code (MCC) via an MCC mapping.
    Mcc = 1,

    /// Category assigned by a user-defined rule matching the transaction label.
    Rule = 2,

    /// Category predicted by the local ML.NET model.
    ML = 3,

    /// Category suggested by the local LLM as a last resort, from the merchant name only.
    AI = 4,

    /// Category set manually by the user. Final: no other step may overwrite it.
    User = 5,
}
