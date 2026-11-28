namespace BlindSpend.Domain.Categories;

// Which step of the categorisation chain set the category, in chain order.
// Values are persisted: never renumber them.
public enum CategorySource
{
    Provider = 0, // category from the bank aggregator
    Mcc = 1,      // merchant category code mapping
    Rule = 2,     // user-defined rule
    ML = 3,       // local ML.NET model
    AI = 4,       // local LLM, last resort, merchant name only
    User = 5,     // set by the user: final, never overwritten
}
