using BlindSpend.Domain.AiExchanges;
using BlindSpend.Domain.Categories;
using BlindSpend.Infrastructure.Persistence;
using BlindSpend.Infrastructure.Persistence.Repositories;
using BlindSpend.Infrastructure.Persistence.Seed;

namespace BlindSpend.IntegrationTests.Persistence;

[Collection(PostgresCollection.Name)]
public class AiPersistenceTests(PostgresFixture fixture)
{
    // ---- AiExchangeLogRepository ----

    [Fact]
    public async Task GetLatestAsync_SeveralLogs_ReturnsNewestFirstLimitedToCount()
    {
        // Arrange: far-future dates so these are the newest rows of the shared database.
        var marker = TestData.UniqueId();
        var oldest = new AiExchangeLog(marker, "Question", "{}", new DateTimeOffset(2099, 1, 1, 0, 0, 0, TimeSpan.Zero));
        var middle = new AiExchangeLog(marker, "GetSpending", "{}", new DateTimeOffset(2099, 1, 2, 0, 0, 0, TimeSpan.Zero));
        var newest = new AiExchangeLog(marker, "GetSpending", "{}", new DateTimeOffset(2099, 1, 3, 0, 0, 0, TimeSpan.Zero));
        await using (var context = fixture.CreateContext())
        {
            var repository = new AiExchangeLogRepository(context);
            repository.Add(oldest);
            repository.Add(newest);
            repository.Add(middle);
            await new UnitOfWork(context).SaveChangesAsync(CancellationToken.None);
        }

        await using var readContext = fixture.CreateContext();

        // Act
        var latest = await new AiExchangeLogRepository(readContext).GetLatestAsync(2, CancellationToken.None);

        // Assert
        Assert.Equal([newest.Id, middle.Id], latest.Select(l => l.Id));
    }

    // ---- BudgetQueries: SUM computed by PostgreSQL ----

    [Fact]
    public async Task GetSpendingAsync_CategoryAndMonth_SumsOnlyExpensesOfThoseCategoriesInRange()
    {
        // Arrange: a dedicated category, so other tests' data never counts.
        var category = new Category("Spending-" + TestData.UniqueId()[..8]);
        var account = TestData.Account();
        var november = new DateOnly(2026, 11, 15);
        await using (var context = fixture.CreateContext())
        {
            context.Categories.Add(category);
            context.Accounts.Add(account);
            context.Transactions.AddRange(
                Categorised(account.Id, -42.80m, november, category.Id),
                Categorised(account.Id, -12.90m, new DateOnly(2026, 11, 1), category.Id),   // first day included
                Categorised(account.Id, -56.20m, new DateOnly(2026, 11, 30), category.Id),  // last day included
                Categorised(account.Id, -99.00m, new DateOnly(2026, 10, 31), category.Id),  // other month
                Categorised(account.Id, 20.00m, november, category.Id),                    // a refund is not spending
                Categorised(account.Id, -500.00m, november, ReferenceData.CategoryIds.Housing)); // other category
            await context.SaveChangesAsync();
        }

        await using var readContext = fixture.CreateContext();

        // Act
        var spending = await new BudgetQueries(readContext).GetSpendingAsync(
            [category.Id], new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 30), CancellationToken.None);

        // Assert: exact and positive.
        Assert.Equal(111.90m, spending);
    }

    [Fact]
    public async Task GetSpendingAsync_NothingSpent_ReturnsZero()
    {
        // Arrange
        await using var context = fixture.CreateContext();

        // Act
        var spending = await new BudgetQueries(context).GetSpendingAsync(
            [Guid.CreateVersion7()], new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 30), CancellationToken.None);

        // Assert
        Assert.Equal(0m, spending);
    }

    private static BlindSpend.Domain.Transactions.Transaction Categorised(
        Guid accountId, decimal amount, DateOnly bookingDate, Guid categoryId)
    {
        var transaction = TestData.Transaction(accountId, amount: amount, bookingDate: bookingDate);
        transaction.AssignCategory(categoryId, CategorySource.Mcc);
        return transaction;
    }
}
