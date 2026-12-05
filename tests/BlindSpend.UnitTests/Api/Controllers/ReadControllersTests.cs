using BlindSpend.Api.Contracts;
using BlindSpend.Api.Controllers;
using BlindSpend.Application.Categorisation;
using BlindSpend.Application.Persistence;
using BlindSpend.Domain.Categories;
using BlindSpend.UnitTests.TestDoubles;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BlindSpend.UnitTests.Api.Controllers;

// GET /api/categories and GET /api/spending: read endpoints for the web app.
public class ReadControllersTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 29, 10, 0, 0, TimeSpan.Zero);
    private static readonly Category Transport = new("Transport");
    private static readonly Category Fuel = new("Fuel", Transport.Id);
    private static readonly Category Groceries = new("Groceries");

    private readonly Mock<ICategorisationDataRepository> _categorisationData = new();
    private readonly Mock<IBudgetQueries> _queries = new();

    public ReadControllersTests()
    {
        _categorisationData
            .Setup(r => r.LoadAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CategorisationData([Transport, Fuel, Groceries], [], []));
    }

    // ---- Categories ----

    [Fact]
    public async Task Categories_GetAll_ReturnsEveryCategorySortedByNameWithParent()
    {
        // Arrange
        var controller = new CategoriesController(_categorisationData.Object);

        // Act
        var response = await controller.GetAll(CancellationToken.None);

        // Assert
        var list = Assert.IsAssignableFrom<IReadOnlyList<CategoryDto>>(Assert.IsType<OkObjectResult>(response.Result).Value);
        Assert.Equal(["Fuel", "Groceries", "Transport"], list.Select(c => c.Name));
        Assert.Equal(Transport.Id, list.Single(c => c.Name == "Fuel").ParentId);
    }

    // ---- Spending ----

    private SpendingController CreateSpendingController() =>
        new(_queries.Object, _categorisationData.Object, new FixedTimeProvider(Now));

    [Fact]
    public async Task Spending_Get_ReturnsLinesWithNamesAndTheTotal()
    {
        // Arrange
        _queries
            .Setup(q => q.GetSpendingByCategoryAsync(new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 30), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new CategorySpending(Groceries.Id, 225.50m), new CategorySpending(null, 61.20m)]);

        // Act
        var response = await CreateSpendingController().Get(month: null, CancellationToken.None);

        // Assert
        var body = Assert.IsType<SpendingResponse>(Assert.IsType<OkObjectResult>(response.Result).Value);
        Assert.Equal("2026-11", body.Month);
        Assert.Equal(286.70m, body.TotalSpent);
        Assert.Equal(
            [new SpendingLine(Groceries.Id, "Groceries", 225.50m), new SpendingLine(null, null, 61.20m)],
            body.Lines);
    }

    [Fact]
    public async Task Spending_GivenMonth_QueriesThatMonth()
    {
        // Arrange
        _queries
            .Setup(q => q.GetSpendingByCategoryAsync(It.IsAny<DateOnly>(), It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        // Act
        var response = await CreateSpendingController().Get("2026-10", CancellationToken.None);

        // Assert
        var body = Assert.IsType<SpendingResponse>(Assert.IsType<OkObjectResult>(response.Result).Value);
        Assert.Equal("2026-10", body.Month);
        Assert.Equal(0m, body.TotalSpent);
        _queries.Verify(q => q.GetSpendingByCategoryAsync(
            new DateOnly(2026, 10, 1), new DateOnly(2026, 10, 31), It.IsAny<CancellationToken>()));
    }

    [Fact]
    public async Task Spending_InvalidMonth_ReturnsBadRequest()
    {
        // Act
        var response = await CreateSpendingController().Get("last month", CancellationToken.None);

        // Assert
        Assert.IsType<BadRequestObjectResult>(response.Result);
    }
}
