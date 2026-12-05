namespace BlindSpend.Application.Assistant;

// A function the model asked to call, with its arguments as text.
public sealed record FunctionCall(string Name, IReadOnlyDictionary<string, string?> Arguments)
{
    public string? Argument(string name) =>
        Arguments.FirstOrDefault(a => string.Equals(a.Key, name, StringComparison.OrdinalIgnoreCase)).Value;
}
