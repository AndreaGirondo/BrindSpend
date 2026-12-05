namespace BlindSpend.Application.Assistant;

// The model's answer, plus the transparency log entries of every send made to produce it.
public sealed record AssistantAnswer(string Text, IReadOnlyList<Guid> TransparencyLogIds);
