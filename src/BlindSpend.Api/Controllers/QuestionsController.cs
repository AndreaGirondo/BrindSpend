using BlindSpend.Api.Contracts;
using BlindSpend.Application.Assistant;
using BlindSpend.Application.Privacy;
using Microsoft.AspNetCore.Mvc;

namespace BlindSpend.Api.Controllers;

[ApiController]
[Route("api/questions")]
public class QuestionsController(AssistantService assistant) : ControllerBase
{
    // "How much did I spend on restaurants this month?" The AI never sees the transactions:
    // it calls typed functions and only gets rounded totals back.
    [HttpPost]
    [ProducesResponseType<AskQuestionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<AskQuestionResponse>> Ask(AskQuestionRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var answer = await assistant.AskAsync(request.Question, cancellationToken);
            return Ok(new AskQuestionResponse(answer.Text, answer.TransparencyLogIds));
        }
        catch (AiUnavailableException)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new ProblemDetails
            {
                Status = StatusCodes.Status503ServiceUnavailable,
                Title = "The AI assistant is unavailable.",
                Detail = "The AI model is not configured or cannot be reached. Try again later.",
            });
        }
    }
}
