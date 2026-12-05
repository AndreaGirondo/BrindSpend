using BlindSpend.Application.Persistence;
using BlindSpend.Domain.AiExchanges;

namespace BlindSpend.Application.Privacy;

// Records exactly what the AI model receives, before it is sent, so the user can check it.
// Only PrivacyFilter calls it.
public class TransparencyLogger(IAiExchangeLogRepository logs, IUnitOfWork unitOfWork, TimeProvider timeProvider)
{
    public async Task<Guid> RecordAsync(
        string question, string functionCalled, string payloadSent, CancellationToken cancellationToken)
    {
        var log = new AiExchangeLog(question, functionCalled, payloadSent, timeProvider.GetUtcNow());
        logs.Add(log);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return log.Id;
    }
}
