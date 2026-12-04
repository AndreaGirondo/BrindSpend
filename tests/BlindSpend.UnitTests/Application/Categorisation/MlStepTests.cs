using BlindSpend.Application.Categorisation;
using BlindSpend.Domain.Categories;
using BlindSpend.Domain.Transactions;
using Moq;
using static BlindSpend.UnitTests.Application.Categorisation.CategorisationTestData;

namespace BlindSpend.UnitTests.Application.Categorisation;

public class MlStepTests
{
    private readonly Mock<ICategoryClassifier> _classifier = new();

    private Guid? FindCategory(CategoryPrediction? prediction)
    {
        _classifier.Setup(c => c.Predict(It.IsAny<Transaction>())).Returns(prediction);
        return new MlStep(_classifier.Object).FindCategory(Transaction(), Data());
    }

    [Fact]
    public void Source_Always_IsMl()
    {
        // Act & Assert
        Assert.Equal(CategorySource.ML, new MlStep(_classifier.Object).Source);
    }

    [Theory]
    [InlineData(0.70f)]   // exactly the threshold
    [InlineData(0.95f)]
    [InlineData(1.00f)]
    public void FindCategory_ConfidenceAtOrAboveThreshold_ReturnsPrediction(float confidence)
    {
        // Act
        var categoryId = FindCategory(new CategoryPrediction(Groceries.Id, confidence));

        // Assert
        Assert.Equal(Groceries.Id, categoryId);
    }

    [Theory]
    [InlineData(0.69f)]
    [InlineData(0.30f)]
    [InlineData(0.00f)]
    public void FindCategory_ConfidenceBelowThreshold_ReturnsNull(float confidence)
    {
        // Act
        var categoryId = FindCategory(new CategoryPrediction(Groceries.Id, confidence));

        // Assert: better uncategorised than wrong.
        Assert.Null(categoryId);
    }

    [Fact]
    public void FindCategory_ClassifierNotTrained_ReturnsNull()
    {
        // Act
        var categoryId = FindCategory(prediction: null);

        // Assert
        Assert.Null(categoryId);
    }
}
