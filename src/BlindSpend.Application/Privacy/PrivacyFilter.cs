using System.Globalization;
using System.Text.Json;
using BlindSpend.Application.Assistant;
using BlindSpend.Application.Categorisation;
using BlindSpend.Domain.Categories;
using Microsoft.Extensions.AI;

namespace BlindSpend.Application.Privacy;

// The only component allowed to talk to the AI model (IChatClient).
// Everything it sends is either the user's question, category names, function declarations,
// rounded totals or, for categorisation, a merchant name alone. Every send is logged first.
public class PrivacyFilter(IChatClient chatClient, TransparencyLogger transparencyLogger, TimeProvider timeProvider)
    : IAiCategorySuggester
{
    public const int MaxRounds = 4;

    private const string Unknown = "UNKNOWN";
    private const string CategorisationQuestion = "Categorisation of a merchant";

    // ---- Categorisation, level 5 ----

    public async Task<Guid?> SuggestCategoryAsync(
        string merchantName, IReadOnlyList<Category> categories, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(merchantName);
        if (categories.Count == 0)
        {
            return null;
        }

        var system =
            "You classify a merchant into one of the user's spending categories. " +
            $"Reply with exactly one category name from the list, or {Unknown} if you are not sure. No other text.";
        var user = $"Categories: {string.Join(", ", categories.Select(c => c.Name))}\nMerchant: {merchantName.Trim()}";

        await transparencyLogger.RecordAsync(CategorisationQuestion, "SuggestCategory", $"{system}\n{user}", cancellationToken);

        try
        {
            var response = await chatClient.GetResponseAsync(
                [new ChatMessage(ChatRole.System, system), new ChatMessage(ChatRole.User, user)],
                cancellationToken: cancellationToken);

            var answer = response.Text.Trim().Trim('"', '\'', '.', ' ');
            return categories.FirstOrDefault(c => string.Equals(c.Name, answer, StringComparison.OrdinalIgnoreCase))?.Id;
        }
        catch (Exception exception) when (exception is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            // The AI is a last resort: if it is down, the transaction simply stays uncategorised.
            return null;
        }
    }

    // ---- Assistant: function calling with rounded results ----

    public async Task<AssistantAnswer> AnswerAsync(
        string question,
        IReadOnlyList<string> categoryNames,
        IReadOnlyList<AITool> functions,
        Func<FunctionCall, CancellationToken, Task<BudgetResult>> executeFunction,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(question);

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var system =
            "You are BlindSpend, a budgeting assistant. You never see the user's transactions. " +
            "To answer, call the functions provided; their amounts are rounded, so say \"about\". " +
            "If no function fits, say you cannot answer. Answer briefly, in the user's language. " +
            $"Today is {today:yyyy-MM-dd}. The user's categories: {string.Join(", ", categoryNames)}.";

        var logIds = new List<Guid>
        {
            await transparencyLogger.RecordAsync(question, "Question", $"{system}\n{question}", cancellationToken),
        };

        List<ChatMessage> messages = [new(ChatRole.System, system), new(ChatRole.User, question)];
        var options = new ChatOptions { Tools = [.. functions] };

        for (var round = 0; round < MaxRounds; round++)
        {
            var response = await SendAsync(messages, options, cancellationToken);
            var calls = response.Messages.SelectMany(m => m.Contents).OfType<FunctionCallContent>().ToList();

            if (calls.Count == 0)
            {
                return new AssistantAnswer(response.Text.Trim(), logIds);
            }

            messages.AddRange(response.Messages);

            foreach (var call in calls)
            {
                var result = await executeFunction(ToFunctionCall(call), cancellationToken);
                var payload = ToModelPayload(result);

                logIds.Add(await transparencyLogger.RecordAsync(question, call.Name, payload, cancellationToken));
                messages.Add(new ChatMessage(ChatRole.Tool, [new FunctionResultContent(call.CallId, payload)]));
            }
        }

        return new AssistantAnswer("Sorry, I could not answer this question.", logIds);
    }

    // The single place where a budget result becomes text for the model: rounded, aggregated, no ids.
    public static string ToModelPayload(BudgetResult result) => result switch
    {
        SpendingResult s => JsonSerializer.Serialize(new
        {
            category = s.Category,
            period = s.Period,
            totalSpent = PrivacyRounding.Round(s.Total),
            rounded = true,
        }),
        MarginResult m => JsonSerializer.Serialize(new
        {
            period = m.Period,
            remainingAfterExpenses = PrivacyRounding.Round(m.Margin),
            rounded = true,
        }),
        FunctionError e => JsonSerializer.Serialize(new { error = e.Message }),
        _ => throw new ArgumentOutOfRangeException(nameof(result), "Unknown budget result."),
    };

    private async Task<ChatResponse> SendAsync(
        List<ChatMessage> messages, ChatOptions options, CancellationToken cancellationToken)
    {
        try
        {
            return await chatClient.GetResponseAsync(messages, options, cancellationToken);
        }
        catch (Exception exception) when (exception is not AiUnavailableException
            && (exception is not OperationCanceledException || !cancellationToken.IsCancellationRequested))
        {
            throw new AiUnavailableException("The AI model could not be reached.", exception);
        }
    }

    private static FunctionCall ToFunctionCall(FunctionCallContent call) =>
        new(
            call.Name,
            (call.Arguments ?? new Dictionary<string, object?>()).ToDictionary(
                a => a.Key,
                a => a.Value switch
                {
                    null => null,
                    JsonElement { ValueKind: JsonValueKind.String } json => json.GetString(),
                    IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
                    var other => other.ToString(),
                }));
}
