using Microsoft.Extensions.AI;

namespace BlindSpend.IntegrationTests.TestDoubles;

// Scripted AI model for end-to-end tests: no Ollama needed. Records everything it receives.
public sealed class ScriptedChatClient : IChatClient
{
    private readonly Queue<ChatResponse> _responses = new();

    public List<IReadOnlyList<ChatMessage>> Requests { get; } = [];

    // Answer given once the scripted ones are used up.
    public string DefaultAnswer { get; set; } = "UNKNOWN";

    public IEnumerable<string> AllTextReceived => Requests.SelectMany(r => r).Select(m =>
        string.Join(" ", m.Contents.Select(c => c switch
        {
            TextContent text => text.Text,
            FunctionResultContent result => result.Result?.ToString() ?? "",
            _ => "",
        })));

    public ScriptedChatClient RespondsWith(string text)
    {
        _responses.Enqueue(new ChatResponse(new ChatMessage(ChatRole.Assistant, text)));
        return this;
    }

    public ScriptedChatClient RespondsWithFunctionCall(string name, IDictionary<string, object?> arguments)
    {
        _responses.Enqueue(new ChatResponse(
            new ChatMessage(ChatRole.Assistant, [new FunctionCallContent("call-1", name, arguments)])));
        return this;
    }

    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        Requests.Add(messages.ToList());
        return Task.FromResult(_responses.Count > 0
            ? _responses.Dequeue()
            : new ChatResponse(new ChatMessage(ChatRole.Assistant, DefaultAnswer)));
    }

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException();

    public object? GetService(Type serviceType, object? serviceKey = null) => null;

    public void Dispose()
    {
    }
}
