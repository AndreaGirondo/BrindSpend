using BlindSpend.Api.Contracts;
using BlindSpend.Application.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace BlindSpend.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(ICategorisationDataRepository categorisationData) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CategoryDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetAll(CancellationToken cancellationToken)
    {
        var categories = (await categorisationData.LoadAsync(cancellationToken)).Categories;

        return Ok(categories
            .OrderBy(c => c.Name, StringComparer.Ordinal)
            .Select(c => new CategoryDto(c.Id, c.Name, c.ParentId))
            .ToList());
    }
}
