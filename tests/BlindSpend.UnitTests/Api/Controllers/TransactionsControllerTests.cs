using BlindSpend.Api.Contracts;
using BlindSpend.Api.Controllers;
using BlindSpend.Application.Categorisation;
using BlindSpend.Application.Persistence;
using BlindSpend.Domain.Categories;
using BlindSpend.Domain.Transactions;
using BlindSpend.UnitTests.Application.Categorisation;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BlindSpend.UnitTests.Api.Controllers;

public class TransactionsControllerTests
{
    private readonly List<Transaction> _transactions = [];

    // The services are concrete classes: the controller is tested with the real ones over mocked repositories.
    private TransactionsController CreateController()
    {
        var transactions = new Mock<ITransactionRepository>();
        transactions
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid id, CancellationToken _) => _transactions.FirstOrDefault(t => t.Id == id));
        transactions
            .Setup(r => r.GetUncategorisedAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var categories = new Mock<ICategoryRepository>();
        categories
            .Setup(r => r.ExistsAsync(CategorisationTestData.Groceries.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var categorisationData = new Mock<ICategorisationDataRepository>();
        categorisationData
            .Setup(r => r.LoadAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(CategorisationTestData.Data());

        var unitOfWork = new Mock<IUnitOfWork>();
        var correction = new CategoryCorrectionService(
            transactions.Object,
            categories.Object,
            new Mock<ICategoryRuleRepository>().Object,
            unitOfWork.Object,
            new CategorisationService(transactions.Object, categorisationData.Object, new Mock<ICategoryClassifier>().Object, new Mock<IAiCategorySuggester>().Object, unitOfWork.Object));

        return new TransactionsController(correction);
    }

    [Fact]
    public async Task SetCategory_ValidCorrection_ReturnsOkWithRuleCreated()
    {
        // Arrange
        var transaction = CategorisationTestData.Transaction("CB SQ *MARCHE BIO 20/11");
        _transactions.Add(transaction);
        var controller = CreateController();

        // Act
        var response = await controller.SetCategory(
            transaction.Id, new SetCategoryRequest(CategorisationTestData.Groceries.Id), CancellationToken.None);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(response.Result);
        Assert.Equal(new SetCategoryResponse(RuleCreated: true, OtherTransactionsCategorised: 0), ok.Value);
        Assert.Equal(CategorySource.User, transaction.CategorySource);
    }

    [Fact]
    public async Task SetCategory_UnknownTransaction_ReturnsNotFound()
    {
        // Arrange
        var controller = CreateController();

        // Act
        var response = await controller.SetCategory(
            Guid.CreateVersion7(), new SetCategoryRequest(CategorisationTestData.Groceries.Id), CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(response.Result);
    }

    [Fact]
    public async Task SetCategory_UnknownCategory_ReturnsBadRequestOnCategoryId()
    {
        // Arrange
        var transaction = CategorisationTestData.Transaction();
        _transactions.Add(transaction);
        var controller = CreateController();

        // Act
        var response = await controller.SetCategory(
            transaction.Id, new SetCategoryRequest(Guid.CreateVersion7()), CancellationToken.None);

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(response.Result);
        var problem = Assert.IsType<ValidationProblemDetails>(badRequest.Value);
        Assert.Contains(nameof(SetCategoryRequest.CategoryId), problem.Errors.Keys);
        Assert.Null(transaction.CategorySource);
    }
}
