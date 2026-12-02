using BlindSpend.Application.Categorisation;
using BlindSpend.Domain.Categories;
using static BlindSpend.UnitTests.Application.Categorisation.CategorisationTestData;

namespace BlindSpend.UnitTests.Application.Categorisation;

public class ProviderCategoryStepTests
{
    private readonly ProviderCategoryStep _step = new();

    [Fact]
    public void Source_Always_IsProvider()
    {
        // Act & Assert
        Assert.Equal(CategorySource.Provider, _step.Source);
    }

    [Theory]
    [InlineData("Groceries")]
    [InlineData("groceries")]          // case-insensitive
    [InlineData("  Groceries  ")]      // trimmed
    public void FindCategory_ProviderCategoryMatchesOurCategory_ReturnsIt(string providerCategory)
    {
        // Arrange
        var transaction = Transaction(providerCategory: providerCategory);

        // Act
        var categoryId = _step.FindCategory(transaction, Data());

        // Assert
        Assert.Equal(Groceries.Id, categoryId);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Gambling")]           // the aggregator knows a category we do not have
    public void FindCategory_NoMatchingProviderCategory_ReturnsNull(string? providerCategory)
    {
        // Arrange
        var transaction = Transaction(providerCategory: providerCategory);

        // Act
        var categoryId = _step.FindCategory(transaction, Data());

        // Assert
        Assert.Null(categoryId);
    }
}
