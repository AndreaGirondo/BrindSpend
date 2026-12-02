using System.ComponentModel.DataAnnotations;
using BlindSpend.Application.Sync;
using Microsoft.AspNetCore.Mvc;

namespace BlindSpend.Api.Controllers;

[ApiController]
[Route("api/sync")]
public class SyncController(SyncService syncService, TimeProvider timeProvider) : ControllerBase
{
    public const int DefaultDays = 90;
    public const int MaxDays = 365;

    // Imports the last N days from the bank, today included. Returns counts only, never transaction data.
    // [ApiController] turns an out-of-range "days" into a 400 ValidationProblem automatically.
    [HttpPost]
    [ProducesResponseType<SyncResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SyncResult>> Sync(
        [FromQuery, Range(1, MaxDays)] int days = DefaultDays,
        CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var from = today.AddDays(-(days - 1));

        var result = await syncService.SyncAsync(from, today, cancellationToken);

        return Ok(result);
    }
}
