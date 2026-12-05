using BlindSpend.Application.Privacy;
using Microsoft.Extensions.AI;

namespace BlindSpend.Infrastructure.Ai;

// Used when no AI model is configured (CI, tests, "dotnet run" without Aspire):
// the app still works, categorisation skips level 5 and the assistant answers 503.
public sealed class UnavailableChatClient : IChatClient
{
    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        throw new AiUnavailableException("No AI model is configured.");

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        throw new AiUnavailableException("No AI model is configured.");

    public object? GetService(Type serviceType, object? serviceKey = null) => null;

    public void Dispose()
    {
    }
}
