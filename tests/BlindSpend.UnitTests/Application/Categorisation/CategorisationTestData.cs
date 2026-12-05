using BlindSpend.Application.Categorisation;
using BlindSpend.Domain.Categories;
using BlindSpend.Domain.Transactions;

namespace BlindSpend.UnitTests.Application.Categorisation;

// Shared builders for the categorisation tests.
internal static class CategorisationTestData
{
    public static readonly Category Groceries = new("Groceries");
    public static readonly Category Restaurants = new("Restaurants");
    public static readonly Category Housing = new("Housing");
    public static readonly Category Banking = new("Banking");

    public static CategorisationData Data(
        IEnumerable<MccMapping>? mccMappings = null,
        IEnumerable<CategoryRule>? rules = null) =>
        new(
            [Groceries, Restaurants, Housing, Banking],
            mccMappings?.ToList() ?? [],
            rules?.ToList() ?? []);

    public static Transaction Transaction(
        string rawLabel = "CB SOMEWHERE 20/11",
        string? mcc = null,
        string? providerCategory = null,
        string? merchant = null) =>
        new(
            Guid.CreateVersion7(), "Fake", Guid.NewGuid().ToString("N"), -42.50m, "EUR",
            new DateOnly(2026, 11, 20), null, rawLabel, merchant, mcc, providerCategory, TransactionStatus.Booked);
}
