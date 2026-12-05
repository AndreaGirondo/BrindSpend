using System.Text.Json;
using Microsoft.Extensions.AI;

namespace BlindSpend.UnitTests.TestDoubles;

// Scripted AI model: replies in the order given and records everything it receives,
// so tests can prove what the model saw (and what it never saw).
public sealed class FakeChatClient : IChatClient
{
    private readonly Queue<ChatResponse> _responses = new();

    public List<IReadOnlyList<ChatMessage>> Requests { get; } = [];
    public List<ChatOptions?> Options { get; } = [];
    public Exception? ExceptionToThrow { get; set; }
    public Action? OnRequest { get; set; }

    // Every piece of text the model received, across all requests (messages and function results).
    public IEnumerable<string> AllTextReceived => Requests.SelectMany(r => r).Select(TextOf);

    public FakeChatClient RespondsWith(string text)
    {
        _responses.Enqueue(new ChatResponse(new ChatMessage(ChatRole.Assistant, text)));
        return this;
    }

    public FakeChatClient RespondsWithFunctionCall(string name, IDictionary<string, object?> arguments, string callId = "call-1")
    {
        _responses.Enqueue(new ChatResponse(
            new ChatMessage(ChatRole.Assistant, [new FunctionCallContent(callId, name, arguments)])));
        return this;
    }

    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Requests.Add(messages.ToList()); // copy: the caller keeps adding to its own list
        Options.Add(options);
        OnRequest?.Invoke();

        if (ExceptionToThrow is not null)
        {
            throw ExceptionToThrow;
        }

        return Task.FromResult(_responses.Count > 0
            ? _responses.Dequeue()
            : new ChatResponse(new ChatMessage(ChatRole.Assistant, "No scripted answer left.")));
    }

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException();

    public object? GetService(Type serviceType, object? serviceKey = null) => null;

    public void Dispose()
    {
    }

    public static string TextOf(ChatMessage message) =>
        string.Join(" ", message.Contents.Select(content => content switch
        {
            TextContent text => text.Text,
            FunctionResultContent result => result.Result?.ToString() ?? "",
            FunctionCallContent call => $"{call.Name} {JsonSerializer.Serialize(call.Arguments)}",
            _ => "",
        }));
}
