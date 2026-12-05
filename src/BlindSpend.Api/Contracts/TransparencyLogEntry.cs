namespace BlindSpend.Api.Contracts;

// One send to the AI model, exactly as the model received it.
public record TransparencyLogEntry(
    Guid Id, DateTimeOffset CreatedAt, string Question, string FunctionCalled, string PayloadSent);
