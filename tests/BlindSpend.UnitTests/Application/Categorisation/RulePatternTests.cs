using BlindSpend.Application.Categorisation;
using BlindSpend.Domain.Categories;

namespace BlindSpend.UnitTests.Application.Categorisation;

public class RulePatternTests
{
    [Theory]
    [InlineData("CB SQ *MARCHE BIO 20/11", "SQ *MARCHE BIO")]                 // card prefix and date removed
    [InlineData("CB PAYPAL *ONLINESHOP 03/11/2026", "PAYPAL *ONLINESHOP")]   // date with year
    [InlineData("PRLV SEPA LOYER SCI DUPONT", "LOYER SCI DUPONT")]           // direct debit prefix
    [InlineData("VIR SEPA SALAIRE ACME SAS", "SALAIRE ACME SAS")]            // transfer prefix
    [InlineData("PRLV NETFLIX.COM", "NETFLIX.COM")]
    [InlineData("  cb   le petit   bistro 14/11 ", "LE PETIT BISTRO")]       // case and spaces normalised
    public void From_LabelWithoutMerchant_KeepsTheStablePart(string rawLabel, string expected)
    {
        // Act
        var pattern = RulePattern.From(rawLabel, merchant: null);

        // Assert
        Assert.Equal(expected, pattern);
    }

    [Fact]
    public void From_MerchantKnown_UsesMerchant()
    {
        // Act
        var pattern = RulePattern.From("CB CARREFOUR CITY 20/11", merchant: "Carrefour");

        // Assert: the merchant name is the most stable identifier.
        Assert.Equal("CARREFOUR", pattern);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void From_BlankMerchant_FallsBackToLabel(string merchant)
    {
        // Act
        var pattern = RulePattern.From("CB SQ *MARCHE BIO 20/11", merchant);

        // Assert
        Assert.Equal("SQ *MARCHE BIO", pattern);
    }

    [Theory]
    [InlineData("CB 20/11")]          // nothing left but the prefix and the date
    [InlineData("CB AB 20/11")]       // too short to identify a merchant
    [InlineData("PRLV SEPA ")]
    public void From_NothingSpecificLeft_ReturnsNull(string rawLabel)
    {
        // Act
        var pattern = RulePattern.From(rawLabel, merchant: null);

        // Assert: a rule on "CB" alone would match every card payment.
        Assert.Null(pattern);
    }

    [Fact]
    public void From_CardLabel_PatternMatchesTheSameMerchantOnOtherDays()
    {
        // Arrange
        var pattern = RulePattern.From("CB SQ *MARCHE BIO 20/11", merchant: null)!;
        var rule = new CategoryRule(pattern, Guid.CreateVersion7());

        // Act & Assert
        Assert.True(rule.Matches("CB SQ *MARCHE BIO 03/12"));
        Assert.False(rule.Matches("CB CARREFOUR 03/12"));
    }

    [Fact]
    public void From_NullLabel_ThrowsArgumentNullException()
    {
        // Arrange
        var act = () => RulePattern.From(null!, merchant: null);

        // Act
        var exception = Assert.Throws<ArgumentNullException>(act);

        // Assert
        Assert.Equal("rawLabel", exception.ParamName);
    }
}
