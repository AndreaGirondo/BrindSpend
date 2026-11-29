namespace BlindSpend.Domain.AiExchanges;

// Transparency log: exactly what the AI model received for one question. Immutable.
public class AiExchangeLog
{
    public Guid Id { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public string Question { get; private set; }
    public string FunctionCalled { get; private set; }
    public string PayloadSent { get; private set; } // may be empty, never null

    // createdAt is passed in (not DateTimeOffset.UtcNow) so the class stays testable.
    public AiExchangeLog(string question, string functionCalled, string payloadSent, DateTimeOffset createdAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(question);
        ArgumentException.ThrowIfNullOrWhiteSpace(functionCalled);
        ArgumentNullException.ThrowIfNull(payloadSent);

        if (createdAt == default)
        {
            throw new ArgumentException("Creation date is required.", nameof(createdAt));
        }

        Id = Guid.CreateVersion7();
        CreatedAt = createdAt.ToUniversalTime(); // always UTC: same instant, single time zone in storage
        Question = question;
        FunctionCalled = functionCalled;
        PayloadSent = payloadSent;
    }
}
