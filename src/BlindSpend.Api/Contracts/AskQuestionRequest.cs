using System.ComponentModel.DataAnnotations;
using BlindSpend.Application.Assistant;

namespace BlindSpend.Api.Contracts;

// Body of POST /api/questions. On a record, MVC reads validation attributes from the constructor
// parameter: a [property: ...] target is rejected at runtime.
public record AskQuestionRequest(
    [Required, StringLength(AssistantService.MaxQuestionLength, MinimumLength = 1)] string Question);
