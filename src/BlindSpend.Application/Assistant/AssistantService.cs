using BlindSpend.Application.Persistence;
using BlindSpend.Application.Privacy;

namespace BlindSpend.Application.Assistant;

// Answers a budget question in natural language. The model only gets the question, the category
// names and the function declarations; the figures come back rounded through PrivacyFilter.
public class AssistantService(
    PrivacyFilter privacyFilter, BudgetFunctions budgetFunctions, ICategorisationDataRepository categorisationData)
{
    public const int MaxQuestionLength = 500;

    public async Task<AssistantAnswer> AskAsync(string question, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(question);
        if (question.Length > MaxQuestionLength)
        {
            throw new ArgumentException($"A question is at most {MaxQuestionLength} characters.", nameof(question));
        }

        var categories = (await categorisationData.LoadAsync(cancellationToken)).Categories;

        return await privacyFilter.AnswerAsync(
            question.Trim(),
            categories.Select(c => c.Name).Order(StringComparer.Ordinal).ToList(),
            BudgetFunctions.Declarations,
            budgetFunctions.ExecuteAsync,
            cancellationToken);
    }
}
