using BlindSpend.Application.BankData;
using BlindSpend.Application.Sync;
using BlindSpend.Domain.Transactions;
using BlindSpend.Infrastructure.BankData.Fake;
using BlindSpend.Infrastructure.Persistence;
using BlindSpend.Infrastructure.Persistence.Repositories;
using BlindSpend.IntegrationTests.Persistence;
using BlindSpend.IntegrationTests.TestDoubles;
using Microsoft.EntityFrameworkCore;

namespace BlindSpend.IntegrationTests.Sync;

// SyncService + EF Core repositories + FakeDataProvider on a real PostgreSQL.
[Collection(PostgresCollection.Name)]
public class SyncEndToEndTests(PostgresFixture fixture)
{
    private static readonly DateOnly Today = new(2026, 11, 29);
    private static readonly DateOnly From = Today.AddDays(-89);

    // A unique provider name per test keeps its accounts and transactions apart from other tests.
    private readonly string _providerName = "Fake-" + TestData.UniqueId()[..8];

    private IBankDataProvider BankOn(DateOnly day) =>
        new RenamedBankDataProvider(new FakeDataProvider(FixedTimeProvider.On(day)), _providerName);

    // One context per sync, like one HTTP request in the API.
    private async Task<SyncResult> SyncAsync(IBankDataProvider bank, DateOnly from, DateOnly to)
    {
        await using var context = fixture.CreateContext();
        var service = new SyncService(
            bank, new AccountRepository(context), new TransactionRepository(context), new UnitOfWork(context));
        return await service.SyncAsync(from, to, CancellationToken.None);
    }

    private async Task<List<Transaction>> StoredTransactionsAsync()
    {
        await using var context = fixture.CreateContext();
        return await context.Transactions.Where(t => t.Provider == _providerName).ToListAsync();
    }

    [Fact]
    public async Task SyncAsync_FirstRun_ImportsTheWholeFakeBank()
    {
        // Arrange
        var bank = BankOn(Today);
        var checking = await bank.GetTransactionsAsync("fake-checking", From, Today, CancellationToken.None);
        var savings = await bank.GetTransactionsAsync("fake-savings", From, Today, CancellationToken.None);

        // Act
        var result = await SyncAsync(bank, From, Today);

        // Assert
        Assert.Equal(2, result.AccountsAdded);
        Assert.Equal(checking.Count + savings.Count, result.TransactionsAdded);
        Assert.Equal(checking.Count + savings.Count, (await StoredTransactionsAsync()).Count);
    }

    [Fact]
    public async Task SyncAsync_SecondRunSameDay_AddsNothing()
    {
        // Arrange
        await SyncAsync(BankOn(Today), From, Today);
        var countAfterFirstRun = (await StoredTransactionsAsync()).Count;

        // Act
        var result = await SyncAsync(BankOn(Today), From, Today);

        // Assert
        Assert.Equal(new SyncResult(0, 0, 0, 0), result);
        Assert.Equal(countAfterFirstRun, (await StoredTransactionsAsync()).Count);
    }

    [Fact]
    public async Task SyncAsync_ThreeDaysLater_BooksPendingWithoutDuplicates()
    {
        // Arrange
        await SyncAsync(BankOn(Today), From, Today);
        var pendingBefore = (await StoredTransactionsAsync()).Where(t => t.Status == TransactionStatus.Pending).ToList();
        var later = Today.AddDays(3);

        // Act
        var result = await SyncAsync(BankOn(later), From, later);

        // Assert
        Assert.NotEmpty(pendingBefore);
        Assert.Equal(pendingBefore.Count, result.TransactionsBooked);
        Assert.Equal(0, result.TransactionsRemoved);

        var stored = await StoredTransactionsAsync();
        Assert.All(pendingBefore, p => Assert.Equal(TransactionStatus.Booked, stored.Single(t => t.Id == p.Id).Status));
        Assert.Equal(stored.Count, stored.Select(t => t.ExternalId).Distinct().Count()); // no duplicates
    }
}
