using BlindSpend.Application.Categorisation;
using BlindSpend.Domain.Categories;
using static BlindSpend.UnitTests.Application.Categorisation.CategorisationTestData;

namespace BlindSpend.UnitTests.Application.Categorisation;

public class RuleStepTests
{
    private readonly RuleStep _step = new();

    [Fact]
    public void Source_Always_IsRule()
    {
        // Act & Assert
        Assert.Equal(CategorySource.Rule, _step.Source);
    }

    [Fact]
    public void FindCategory_LabelMatchesRule_ReturnsRuleCategory()
    {
        // Arrange
        var data = Data(rules: [new CategoryRule("LOYER", Housing.Id)]);
        var transaction = Transaction(rawLabel: "PRLV SEPA LOYER SCI DUPONT");

        // Act
        var categoryId = _step.FindCategory(transaction, data);

        // Assert
        Assert.Equal(Housing.Id, categoryId);
    }

    [Fact]
    public void FindCategory_NoRuleMatches_ReturnsNull()
    {
        // Arrange
        var data = Data(rules: [new CategoryRule("LOYER", Housing.Id)]);
        var transaction = Transaction(rawLabel: "CB SQ *MARCHE BIO 20/11");

        // Act
        var categoryId = _step.FindCategory(transaction, data);

        // Assert
        Assert.Null(categoryId);
    }

    [Fact]
    public void FindCategory_NoRules_ReturnsNull()
    {
        // Act
        var categoryId = _step.FindCategory(Transaction(), Data());

        // Assert
        Assert.Null(categoryId);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]   // rule order in the database must not matter
    public void FindCategory_SeveralRulesMatch_LongestPatternWins(bool reverseOrder)
    {
        // Arrange
        CategoryRule[] rules =
        [
            new("CARREFOUR", Groceries.Id),
            new("CARREFOUR BANQUE", Banking.Id),
        ];
        var data = Data(rules: reverseOrder ? rules.Reverse() : rules);
        var transaction = Transaction(rawLabel: "PRLV SEPA CARREFOUR BANQUE");

        // Act
        var categoryId = _step.FindCategory(transaction, data);

        // Assert
        Assert.Equal(Banking.Id, categoryId);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FindCategory_TwoMatchingRulesOfSameLength_PicksAlphabeticallyFirst(bool reverseOrder)
    {
        // Arrange
        CategoryRule[] rules =
        [
            new("BISTRO", Restaurants.Id),
            new("ACHATS", Groceries.Id),
        ];
        var data = Data(rules: reverseOrder ? rules.Reverse() : rules);
        var transaction = Transaction(rawLabel: "CB ACHATS BISTRO 20/11");

        // Act
        var categoryId = _step.FindCategory(transaction, data);

        // Assert: deterministic whatever the storage order.
        Assert.Equal(Groceries.Id, categoryId);
    }
}
