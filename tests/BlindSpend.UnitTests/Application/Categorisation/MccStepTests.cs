using BlindSpend.Application.Categorisation;
using BlindSpend.Domain.Categories;
using static BlindSpend.UnitTests.Application.Categorisation.CategorisationTestData;

namespace BlindSpend.UnitTests.Application.Categorisation;

public class MccStepTests
{
    private readonly MccStep _step = new();

    private static CategorisationData DataWithMappings() =>
        Data(mccMappings:
        [
            new MccMapping("5411", Groceries.Id),
            new MccMapping("5812", Restaurants.Id),
        ]);

    [Fact]
    public void Source_Always_IsMcc()
    {
        // Act & Assert
        Assert.Equal(CategorySource.Mcc, _step.Source);
    }

    [Theory]
    [InlineData("5411")]
    [InlineData("5812")]
    public void FindCategory_KnownMcc_ReturnsMappedCategory(string mcc)
    {
        // Arrange
        var transaction = Transaction(mcc: mcc);
        var expected = mcc == "5411" ? Groceries.Id : Restaurants.Id;

        // Act
        var categoryId = _step.FindCategory(transaction, DataWithMappings());

        // Assert
        Assert.Equal(expected, categoryId);
    }

    [Fact]
    public void FindCategory_UnknownMcc_ReturnsNull()
    {
        // Arrange
        var transaction = Transaction(mcc: "7995");

        // Act
        var categoryId = _step.FindCategory(transaction, DataWithMappings());

        // Assert
        Assert.Null(categoryId);
    }

    [Fact]
    public void FindCategory_NoMcc_ReturnsNull()
    {
        // Arrange: transfers and direct debits have no MCC.
        var transaction = Transaction(mcc: null);

        // Act
        var categoryId = _step.FindCategory(transaction, DataWithMappings());

        // Assert
        Assert.Null(categoryId);
    }
}
