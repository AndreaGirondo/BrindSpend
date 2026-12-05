using System.ComponentModel.DataAnnotations;
using BlindSpend.Api.Contracts;
using BlindSpend.Application.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace BlindSpend.Api.Controllers;

[ApiController]
[Route("api/transparency-log")]
public class TransparencyLogController(IAiExchangeLogRepository logs) : ControllerBase
{
    public const int MaxEntries = 200;

    // Everything the AI model received, newest first: the user can check that no raw data was sent.
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<TransparencyLogEntry>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<TransparencyLogEntry>>> GetLatest(
        [FromQuery, Range(1, MaxEntries)] int take = 50,
        CancellationToken cancellationToken = default)
    {
        var latest = await logs.GetLatestAsync(take, cancellationToken);

        return Ok(latest
            .Select(l => new TransparencyLogEntry(l.Id, l.CreatedAt, l.Question, l.FunctionCalled, l.PayloadSent))
            .ToList());
    }
}
