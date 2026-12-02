using BlindSpend.Domain.Categories;

namespace BlindSpend.Application.Categorisation;

// Reference data loaded once per run, so steps stay pure and never query the database.
public sealed record CategorisationData(
    IReadOnlyList<Category> Categories,
    IReadOnlyList<MccMapping> MccMappings,
    IReadOnlyList<CategoryRule> Rules);
