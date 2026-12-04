namespace BlindSpend.Application.Categorisation;

// Confidence is a probability between 0 and 1.
public sealed record CategoryPrediction(Guid CategoryId, float Confidence);
