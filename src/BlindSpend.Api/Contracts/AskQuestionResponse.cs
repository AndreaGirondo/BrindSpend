namespace BlindSpend.Api.Contracts;

// The answer, and the transparency log entries showing exactly what the AI received to produce it.
public record AskQuestionResponse(string Answer, IReadOnlyList<Guid> TransparencyLogIds);
