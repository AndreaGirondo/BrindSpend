using BlindSpend.Api.Contracts;
using BlindSpend.Application.Categorisation;
using BlindSpend.Application.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace BlindSpend.Api.Controllers;

[ApiController]
[Route("api/transactions")]
public class TransactionsController(
    CategoryCorrectionService correctionService,
    ITransactionRepository transactions,
    ICategorisationDataRepository categorisationData,
    TimeProvider timeProvider) : ControllerBase
{
    // Transactions of one month (default: the current one), newest first, for the owner's web app.
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<TransactionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<TransactionDto>>> GetByMonth(
        [FromQuery] string? month = null, CancellationToken cancellationToken = default)
    {
        if (!MonthQuery.TryResolve(month, timeProvider, out var period, out var problem))
        {
            return BadRequest(problem);
        }

        var names = (await categorisationData.LoadAsync(cancellationToken)).Categories.ToDictionary(c => c.Id, c => c.Name);
        var found = await transactions.GetByPeriodAsync(period.From, period.To, cancellationToken);

        return Ok(found.Select(t => new TransactionDto(
                t.Id,
                t.BookingDate,
                t.Amount,
                t.Currency,
                t.RawLabel,
                t.Merchant,
                t.Status.ToString(),
                t.CategoryId,
                t.CategoryId is { } id && names.TryGetValue(id, out var name) ? name : null,
                t.CategorySource?.ToString()))
            .ToList());
    }

    // The user corrects a category: it becomes final, a rule is created from the label,
    // and similar uncategorised transactions are categorised right away.
    [HttpPut("{id:guid}/category")]
    [ProducesResponseType<SetCategoryResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SetCategoryResponse>> SetCategory(
        Guid id, SetCategoryRequest request, CancellationToken cancellationToken)
    {
        var result = await correctionService.CorrectAsync(id, request.CategoryId, cancellationToken);

        return result.Outcome switch
        {
            CorrectionOutcome.TransactionNotFound => NotFound(),
            CorrectionOutcome.CategoryNotFound => BadRequest(CategoryNotFoundProblem()),
            _ => Ok(new SetCategoryResponse(result.RuleCreated, result.OtherTransactionsCategorised)),
        };
    }

    private static ValidationProblemDetails CategoryNotFoundProblem() =>
        new(new Dictionary<string, string[]>
        {
            [nameof(SetCategoryRequest.CategoryId)] = ["This category does not exist."],
        });
}
