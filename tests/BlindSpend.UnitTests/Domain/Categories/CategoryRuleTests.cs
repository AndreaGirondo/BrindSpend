using BlindSpend.Domain.Categories;

namespace BlindSpend.UnitTests.Domain.Categories;

public class CategoryRuleTests
{
    private static readonly Guid ValidCategoryId = Guid.CreateVersion7();

    // ---- Constructor ----

    [Fact]
    public void Constructor_ValidArguments_SetsProperties()
    {
        // Act
        var rule = new CategoryRule("CARREFOUR", ValidCategoryId);

        // Assert
        Assert.Equal("CARREFOUR", rule.Pattern);
        Assert.Equal(ValidCategoryId, rule.CategoryId);
    }

    [Fact]
    public void Constructor_ValidArguments_GeneratesNonEmptyId()
    {
        // Act
        var rule = new CategoryRule("CARREFOUR", ValidCategoryId);

        // Assert
        Assert.NotEqual(Guid.Empty, rule.Id);
    }

    [Theory]
    [InlineData("carrefour")]
    [InlineData("  Carrefour  ")]
    public void Constructor_Pattern_IsTrimmedAndUppercased(string pattern)
    {
        // Act
        var rule = new CategoryRule(pattern, ValidCategoryId);

        // Assert
        Assert.Equal("CARREFOUR", rule.Pattern);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankPattern_ThrowsArgumentException(string? pattern)
    {
        // Arrange
        var act = () => new CategoryRule(pattern!, ValidCategoryId);

        // Act
        var exception = Assert.ThrowsAny<ArgumentException>(act);

        // Assert
        Assert.Equal("pattern", exception.ParamName);
    }

    [Fact]
    public void Constructor_EmptyCategoryId_ThrowsArgumentException()
    {
        // Arrange
        var act = () => new CategoryRule("CARREFOUR", Guid.Empty);

        // Act
        var exception = Assert.Throws<ArgumentException>(act);

        // Assert
        Assert.Equal("categoryId", exception.ParamName);
    }

    // ---- Matches ----

    [Theory]
    [InlineData("CB CARREFOUR 28/11")]
    [InlineData("carrefour market")]
    [InlineData("PRLV SEPA CARREFOUR BANQUE")]
    public void Matches_LabelContainsPattern_ReturnsTrue(string rawLabel)
    {
        // Arrange
        var rule = new CategoryRule("CARREFOUR", ValidCategoryId);

        // Act
        var matches = rule.Matches(rawLabel);

        // Assert
        Assert.True(matches);
    }

    [Theory]
    [InlineData("CB AUCHAN 28/11")]
    [InlineData("CARRE FOUR")]
    [InlineData("")]
    public void Matches_LabelWithoutPattern_ReturnsFalse(string rawLabel)
    {
        // Arrange
        var rule = new CategoryRule("CARREFOUR", ValidCategoryId);

        // Act
        var matches = rule.Matches(rawLabel);

        // Assert
        Assert.False(matches);
    }

    [Fact]
    public void Matches_NullLabel_ThrowsArgumentNullException()
    {
        // Arrange
        var rule = new CategoryRule("CARREFOUR", ValidCategoryId);
        Action act = () => rule.Matches(null!);

        // Act
        var exception = Assert.Throws<ArgumentNullException>(act);

        // Assert
        Assert.Equal("rawLabel", exception.ParamName);
    }

    // ---- ChangeCategory ----

    [Fact]
    public void ChangeCategory_ValidCategory_UpdatesCategoryAndKeepsPattern()
    {
        // Arrange
        var rule = new CategoryRule("CARREFOUR", ValidCategoryId);
        var newCategoryId = Guid.CreateVersion7();

        // Act
        rule.ChangeCategory(newCategoryId);

        // Assert
        Assert.Equal(newCategoryId, rule.CategoryId);
        Assert.Equal("CARREFOUR", rule.Pattern);
    }

    [Fact]
    public void ChangeCategory_EmptyCategoryId_ThrowsAndKeepsCategory()
    {
        // Arrange
        var rule = new CategoryRule("CARREFOUR", ValidCategoryId);
        var act = () => rule.ChangeCategory(Guid.Empty);

        // Act
        var exception = Assert.Throws<ArgumentException>(act);

        // Assert
        Assert.Equal("categoryId", exception.ParamName);
        Assert.Equal(ValidCategoryId, rule.CategoryId);
    }
}
