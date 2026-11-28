using BlindSpend.Domain.Categories;

namespace BlindSpend.UnitTests.Domain.Categories;

public class CategoryTests
{
    // ---- Constructor ----

    [Fact]
    public void Constructor_ValidName_SetsNameAndNoParent()
    {
        // Act
        var category = new Category("Groceries");

        // Assert
        Assert.Equal("Groceries", category.Name);
        Assert.Null(category.ParentId);
    }

    [Fact]
    public void Constructor_ValidArguments_GeneratesNonEmptyId()
    {
        // Act
        var category = new Category("Groceries");

        // Assert
        Assert.NotEqual(Guid.Empty, category.Id);
    }

    [Fact]
    public void Constructor_NameWithSurroundingSpaces_TrimsName()
    {
        // Act
        var category = new Category("  Groceries  ");

        // Assert
        Assert.Equal("Groceries", category.Name);
    }

    [Fact]
    public void Constructor_WithParent_SetsParentId()
    {
        // Arrange
        var parent = new Category("Food");

        // Act
        var category = new Category("Restaurants", parent.Id);

        // Assert
        Assert.Equal(parent.Id, category.ParentId);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankName_ThrowsArgumentException(string? name)
    {
        // Arrange
        var act = () => new Category(name!);

        // Act
        var exception = Assert.ThrowsAny<ArgumentException>(act);

        // Assert
        Assert.Equal("name", exception.ParamName);
    }

    [Fact]
    public void Constructor_EmptyParentId_ThrowsArgumentException()
    {
        // Arrange
        var act = () => new Category("Restaurants", Guid.Empty);

        // Act
        var exception = Assert.Throws<ArgumentException>(act);

        // Assert
        Assert.Equal("parentId", exception.ParamName);
    }

    // ---- SetParent ----

    [Fact]
    public void SetParent_ValidParent_SetsParentId()
    {
        // Arrange
        var parent = new Category("Food");
        var category = new Category("Restaurants");

        // Act
        category.SetParent(parent.Id);

        // Assert
        Assert.Equal(parent.Id, category.ParentId);
    }

    [Fact]
    public void SetParent_Null_RemovesParent()
    {
        // Arrange
        var parent = new Category("Food");
        var category = new Category("Restaurants", parent.Id);

        // Act
        category.SetParent(null);

        // Assert
        Assert.Null(category.ParentId);
    }

    [Fact]
    public void SetParent_OwnId_ThrowsArgumentExceptionAndKeepsParent()
    {
        // Arrange
        var parent = new Category("Food");
        var category = new Category("Restaurants", parent.Id);
        var act = () => category.SetParent(category.Id);

        // Act
        var exception = Assert.Throws<ArgumentException>(act);

        // Assert
        Assert.Equal("parentId", exception.ParamName);
        Assert.Equal(parent.Id, category.ParentId);
    }

    [Fact]
    public void SetParent_EmptyGuid_ThrowsArgumentException()
    {
        // Arrange
        var category = new Category("Restaurants");
        var act = () => category.SetParent(Guid.Empty);

        // Act
        var exception = Assert.Throws<ArgumentException>(act);

        // Assert
        Assert.Equal("parentId", exception.ParamName);
        Assert.Null(category.ParentId);
    }
}
