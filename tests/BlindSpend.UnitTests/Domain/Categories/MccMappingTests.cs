using BlindSpend.Domain.Categories;

namespace BlindSpend.UnitTests.Domain.Categories;

public class MccMappingTests
{
    private static readonly Guid ValidCategoryId = Guid.CreateVersion7();

    [Fact]
    public void Constructor_ValidArguments_SetsProperties()
    {
        // Act
        var mapping = new MccMapping("5411", ValidCategoryId);

        // Assert
        Assert.Equal("5411", mapping.Mcc);
        Assert.Equal(ValidCategoryId, mapping.CategoryId);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("12345")]
    [InlineData("12A4")]
    public void Constructor_InvalidMcc_ThrowsArgumentException(string? mcc)
    {
        // Arrange
        var act = () => new MccMapping(mcc!, ValidCategoryId);

        // Act
        var exception = Assert.ThrowsAny<ArgumentException>(act);

        // Assert
        Assert.Equal("mcc", exception.ParamName);
    }

    [Fact]
    public void Constructor_EmptyCategoryId_ThrowsArgumentException()
    {
        // Arrange
        var act = () => new MccMapping("5411", Guid.Empty);

        // Act
        var exception = Assert.Throws<ArgumentException>(act);

        // Assert
        Assert.Equal("categoryId", exception.ParamName);
    }
}
