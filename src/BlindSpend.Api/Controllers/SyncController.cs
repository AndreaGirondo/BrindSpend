using System.ComponentModel.DataAnnotations;
using BlindSpend.Api.Contracts;
using BlindSpend.Application.Categorisation;
using BlindSpend.Application.Sync;
using Microsoft.AspNetCore.Mvc;

namespace BlindSpend.Api.Controllers;

[ApiController]
[Route("api/sync")]
public class SyncController(
    SyncService syncService,
    CategorisationService categorisationService,
    TimeProvider timeProvider) : ControllerBase
{
    public const int DefaultDays = 90;
    public const int MaxDays = 365;

    // Imports the last N days from the bank, today included, then categorises what is new.
    // Returns counts only, never transaction data.
    // [ApiController] turns an out-of-range "days" into a 400 ValidationProblem automatically.
    [HttpPost]
    [ProducesResponseType<SyncResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SyncResponse>> Sync(
        [FromQuery, Range(1, MaxDays)] int days = DefaultDays,
        CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var from = today.AddDays(-(days - 1));

        var sync = await syncService.SyncAsync(from, today, cancellationToken);
        var categorisation = await categorisationService.CategoriseAsync(cancellationToken);

        return Ok(new SyncResponse(
            sync.AccountsAdded,
            sync.TransactionsAdded,
            sync.TransactionsBooked,
            sync.TransactionsRemoved,
            categorisation.TransactionsCategorised,
            categorisation.StillUncategorised));
    }
}
