using BlindSpend.Application.Assistant;
using BlindSpend.Application.Categorisation;
using BlindSpend.Application.Persistence;
using BlindSpend.Domain.Categories;
using BlindSpend.UnitTests.Application.Privacy;
using Moq;

namespace BlindSpend.UnitTests.Application.Assistant;

public class AssistantServiceTests : PrivacyFilterTestBase
{
    private AssistantService CreateService()
    {
        var categorisationData = new Mock<ICategorisationDataRepository>();
        categorisationData
            .Setup(r => r.LoadAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CategorisationData([new Category("Restaurants"), new Category("Groceries")], [], []));

        return new AssistantService(
            CreateFilter(),
            new BudgetFunctions(categorisationData.Object, new Mock<IBudgetQueries>().Object),
            categorisationData.Object);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task AskAsync_BlankQuestion_ThrowsWithoutCallingTheAi(string question)
    {
        // Act
        var act = () => CreateService().AskAsync(question, CancellationToken.None);

        // Assert
        await Assert.ThrowsAsync<ArgumentException>(act);
        Assert.Empty(Chat.Requests);
    }

    [Fact]
    public async Task AskAsync_QuestionTooLong_ThrowsWithoutCallingTheAi()
    {
        // Arrange
        var question = new string('a', AssistantService.MaxQuestionLength + 1);

        // Act
        var act = () => CreateService().AskAsync(question, CancellationToken.None);

        // Assert
        await Assert.ThrowsAsync<ArgumentException>(act);
        Assert.Empty(Chat.Requests);
    }

    [Fact]
    public async Task AskAsync_ValidQuestion_SendsTrimmedQuestionAndSortedCategoryNames()
    {
        // Arrange
        Chat.RespondsWith("About 310 €.");

        // Act
        var answer = await CreateService().AskAsync("  Restaurants this month?  ", CancellationToken.None);

        // Assert
        Assert.Equal("About 310 €.", answer.Text);
        var request = Chat.Requests[0];
        Assert.Equal("Restaurants this month?", request[1].Text);
        Assert.Contains("Groceries, Restaurants", request[0].Text);
    }
}
