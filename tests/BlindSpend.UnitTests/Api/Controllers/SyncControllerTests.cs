using System.ComponentModel.DataAnnotations;
using System.Reflection;
using BlindSpend.Api.Controllers;
using BlindSpend.Application.BankData;
using BlindSpend.Application.Persistence;
using BlindSpend.Application.Sync;
using BlindSpend.UnitTests.TestDoubles;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BlindSpend.UnitTests.Api.Controllers;

public class SyncControllerTests
{
    private static readonly DateOnly Today = new(2026, 12, 2);

    private readonly Mock<IBankDataProvider> _provider = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public SyncControllerTests()
    {
        // One bank account with no transactions: enough to see which period the controller asks for.
        _provider.SetupGet(p => p.Name).Returns("Fake");
        _provider
            .Setup(p => p.GetAccountsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([new ProviderAccount("acc-1", "Current account", "FR76 •••• 0189", "EUR")]);
        _provider
            .Setup(p => p.GetTransactionsAsync(It.IsAny<string>(), It.IsAny<DateOnly>(), It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
    }

    // SyncService is a concrete class: the controller is tested with the real one over mocked dependencies.
    private SyncController CreateController()
    {
        var transactions = new Mock<ITransactionRepository>();
        transactions
            .Setup(r => r.GetByAccountAsync(It.IsAny<Guid>(), It.IsAny<DateOnly>(), It.IsAny<DateOnly>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var syncService = new SyncService(
            _provider.Object, new Mock<IAccountRepository>().Object, transactions.Object, _unitOfWork.Object);
        var now = new DateTimeOffset(Today.ToDateTime(new TimeOnly(10, 0)), TimeSpan.Zero);

        return new SyncController(syncService, new FixedTimeProvider(now));
    }

    [Fact]
    public async Task Sync_DefaultDays_SyncsLast90DaysEndingToday()
    {
        // Arrange
        var controller = CreateController();

        // Act
        await controller.Sync();

        // Assert: 90 days, today included.
        _provider.Verify(p => p.GetTransactionsAsync("acc-1", Today.AddDays(-89), Today, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(7, -6)]
    [InlineData(365, -364)]
    public async Task Sync_CustomDays_SyncsThatManyDaysEndingToday(int days, int expectedFromOffset)
    {
        // Arrange
        var controller = CreateController();

        // Act
        await controller.Sync(days);

        // Assert
        _provider.Verify(
            p => p.GetTransactionsAsync("acc-1", Today.AddDays(expectedFromOffset), Today, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Sync_Always_ReturnsOkWithCounts()
    {
        // Arrange
        var controller = CreateController();

        // Act
        var response = await controller.Sync();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(response.Result);
        Assert.Equal(new SyncResult(AccountsAdded: 1, TransactionsAdded: 0, TransactionsBooked: 0, TransactionsRemoved: 0), ok.Value);
    }

    [Fact]
    public async Task Sync_Always_SavesChanges()
    {
        // Arrange
        var controller = CreateController();

        // Act
        await controller.Sync();

        // Assert
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void Sync_DaysParameter_IsLimitedFrom1To365()
    {
        // Arrange
        var parameter = typeof(SyncController).GetMethod(nameof(SyncController.Sync))!
            .GetParameters().Single(p => p.Name == "days");

        // Act
        var range = parameter.GetCustomAttribute<RangeAttribute>();

        // Assert: [ApiController] rejects values outside this range with a 400 before the action runs.
        Assert.NotNull(range);
        Assert.Equal(1, range.Minimum);
        Assert.Equal(SyncController.MaxDays, range.Maximum);
    }
}
