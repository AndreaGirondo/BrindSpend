using BlindSpend.Api.Contracts;
using BlindSpend.Application.Categorisation;
using Microsoft.AspNetCore.Mvc;

namespace BlindSpend.Api.Controllers;

[ApiController]
[Route("api/transactions")]
public class TransactionsController(CategoryCorrectionService correctionService) : ControllerBase
{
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
