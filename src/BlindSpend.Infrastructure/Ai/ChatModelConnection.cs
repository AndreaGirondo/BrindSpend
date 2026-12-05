using System.Data.Common;

namespace BlindSpend.Infrastructure.Ai;

// Parses the "chat" connection string injected by Aspire for the Ollama model,
// e.g. "Endpoint=http://localhost:11434;Model=llama3.2". Switching to an Azure-hosted model
// later only changes this configuration and the client built from it.
public sealed record ChatModelConnection(Uri Endpoint, string Model)
{
    public const string ConnectionStringName = "chat";

    public static ChatModelConnection? TryParse(string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return null;
        }

        var builder = new DbConnectionStringBuilder { ConnectionString = connectionString };
        var endpoint = builder.TryGetValue("Endpoint", out var e) ? e?.ToString() : null;
        var model = builder.TryGetValue("Model", out var m) ? m?.ToString() : null;

        return Uri.TryCreate(endpoint, UriKind.Absolute, out var uri) && !string.IsNullOrWhiteSpace(model)
            ? new ChatModelConnection(uri, model)
            : null;
    }
}
