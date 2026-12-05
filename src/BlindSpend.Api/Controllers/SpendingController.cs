using BlindSpend.Api.Contracts;
using BlindSpend.Application.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace BlindSpend.Api.Controllers;

[ApiController]
[Route("api/spending")]
public class SpendingController(
    IBudgetQueries budgetQueries,
    ICategorisationDataRepository categorisationData,
    TimeProvider timeProvider) : ControllerBase
{
    // Spending of one month per category, for the dashboard: exact figures, shown to the user only.
    [HttpGet]
    [ProducesResponseType<SpendingResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SpendingResponse>> Get(
        [FromQuery] string? month = null, CancellationToken cancellationToken = default)
    {
        if (!MonthQuery.TryResolve(month, timeProvider, out var period, out var problem))
        {
            return BadRequest(problem);
        }

        var names = (await categorisationData.LoadAsync(cancellationToken)).Categories.ToDictionary(c => c.Id, c => c.Name);
        var spending = await budgetQueries.GetSpendingByCategoryAsync(period.From, period.To, cancellationToken);

        var lines = spending
            .Select(s => new SpendingLine(
                s.CategoryId, s.CategoryId is { } id && names.TryGetValue(id, out var name) ? name : null, s.Total))
            .ToList();

        return Ok(new SpendingResponse(period.ToString(), lines.Sum(l => l.Total), lines));
    }
}
