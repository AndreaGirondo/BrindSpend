using BlindSpend.Application.Categorisation;
using BlindSpend.Infrastructure.Categorisation;
using static BlindSpend.UnitTests.Application.Categorisation.CategorisationTestData;

namespace BlindSpend.UnitTests.Infrastructure.Categorisation;

// Real ML.NET training on a small fixed data set: no mock, the model is actually learnt.
public class MlCategoryClassifierTests
{
    // Several payments per merchant on different days, as in a real statement.
    private static List<TrainingExample> MerchantHistory()
    {
        var examples = new List<TrainingExample>();
        for (var day = 1; day <= 6; day++)
        {
            examples.Add(new($"CB CARREFOUR MARKET {day:D2}/11", null, null, Groceries.Id));
            examples.Add(new($"CB SUSHI SHOP {day:D2}/11", null, null, Restaurants.Id));
            examples.Add(new($"PRLV SEPA LOYER SCI DUPONT {day:D2}", null, null, Housing.Id));
        }

        return examples;
    }

    [Fact]
    public void Predict_BeforeTraining_ReturnsNull()
    {
        // Arrange
        var classifier = new MlCategoryClassifier();

        // Act
        var prediction = classifier.Predict(Transaction("CB SUSHI SHOP 20/11"));

        // Assert
        Assert.Null(prediction);
    }

    [Fact]
    public void Predict_KnownMerchantOnANewDay_ReturnsItsCategoryWithHighConfidence()
    {
        // Arrange
        var classifier = new MlCategoryClassifier();
        classifier.Train(MerchantHistory());

        // Act
        var prediction = classifier.Predict(Transaction("CB SUSHI SHOP 28/11"));

        // Assert
        Assert.NotNull(prediction);
        Assert.Equal(Restaurants.Id, prediction.CategoryId);
        Assert.True(prediction.Confidence >= MlStep.MinConfidence, $"Confidence was {prediction.Confidence:F2}.");
    }

    [Theory]
    [InlineData("CB CARREFOUR MARKET 28/11")]
    [InlineData("PRLV SEPA LOYER SCI DUPONT")]
    public void Predict_EachTrainedMerchant_ReturnsTheRightCategory(string rawLabel)
    {
        // Arrange
        var classifier = new MlCategoryClassifier();
        classifier.Train(MerchantHistory());
        var expected = rawLabel.Contains("CARREFOUR", StringComparison.Ordinal) ? Groceries.Id : Housing.Id;

        // Act
        var prediction = classifier.Predict(Transaction(rawLabel));

        // Assert
        Assert.Equal(expected, prediction?.CategoryId);
    }

    [Fact]
    public void Predict_Always_ReturnsConfidenceBetweenZeroAndOne()
    {
        // Arrange
        var classifier = new MlCategoryClassifier();
        classifier.Train(MerchantHistory());

        // Act
        var prediction = classifier.Predict(Transaction("CB TOTALLY UNKNOWN PLACE 28/11"));

        // Assert
        Assert.NotNull(prediction);
        Assert.InRange(prediction.Confidence, 0f, 1f);
    }

    [Fact]
    public void Train_TooFewExamples_StaysUntrained()
    {
        // Arrange
        var classifier = new MlCategoryClassifier();
        var examples = MerchantHistory().Take(MlCategoryClassifier.MinExamples - 1).ToList();

        // Act
        classifier.Train(examples);

        // Assert
        Assert.Null(classifier.Predict(Transaction("CB SUSHI SHOP 28/11")));
    }

    [Fact]
    public void Train_SingleCategory_StaysUntrained()
    {
        // Arrange: with one category there is nothing to choose between.
        var classifier = new MlCategoryClassifier();
        var examples = MerchantHistory().Where(e => e.CategoryId == Groceries.Id).ToList();
        examples.AddRange(examples);

        // Act
        classifier.Train(examples);

        // Assert
        Assert.Null(classifier.Predict(Transaction("CB CARREFOUR MARKET 28/11")));
    }

    [Fact]
    public void Train_AgainWithTooLittleData_DropsThePreviousModel()
    {
        // Arrange
        var classifier = new MlCategoryClassifier();
        classifier.Train(MerchantHistory());

        // Act
        classifier.Train([]);

        // Assert: an outdated model must not keep guessing.
        Assert.Null(classifier.Predict(Transaction("CB SUSHI SHOP 28/11")));
    }
}
