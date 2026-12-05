using BlindSpend.Application.Categorisation;
using BlindSpend.Application.Sync;
using BlindSpend.Domain.Categories;
using BlindSpend.Domain.Transactions;
using BlindSpend.Infrastructure.BankData.Fake;
using BlindSpend.Infrastructure.Persistence;
using BlindSpend.Infrastructure.Persistence.Repositories;
using BlindSpend.Infrastructure.Persistence.Seed;
using BlindSpend.IntegrationTests.Persistence;
using BlindSpend.IntegrationTests.TestDoubles;
using Microsoft.EntityFrameworkCore;

namespace BlindSpend.IntegrationTests.Sync;

// Sync from FakeDataProvider, then categorisation with the seeded reference data, on a real PostgreSQL.
[Collection(PostgresCollection.Name)]
public class CategorisationEndToEndTests(PostgresFixture fixture)
{
    private static readonly DateOnly Today = new(2026, 11, 29);
    private static readonly DateOnly From = Today.AddDays(-89);

    private readonly string _providerName = "Fake-" + TestData.UniqueId()[..8];

    private async Task SyncAsync()
    {
        await using var context = fixture.CreateContext();
        var bank = new RenamedBankDataProvider(new FakeDataProvider(FixedTimeProvider.On(Today)), _providerName);
        await new SyncService(bank, new AccountRepository(context), new TransactionRepository(context), new UnitOfWork(context))
            .SyncAsync(From, Today, CancellationToken.None);
    }

    private async Task CategoriseAsync()
    {
        await using var context = fixture.CreateContext();
        await new CategorisationService(
                new TransactionRepository(context), new CategorisationDataRepository(context), new NeverPredictingClassifier(), new NeverSuggestingAi(), new UnitOfWork(context))
            .CategoriseAsync(CancellationToken.None);
    }

    private async Task<List<Transaction>> StoredAsync()
    {
        await using var context = fixture.CreateContext();
        return await context.Transactions.Where(t => t.Provider == _providerName).ToListAsync();
    }

    private static Transaction ByLabel(IEnumerable<Transaction> transactions, string labelPart) =>
        transactions.First(t => t.RawLabel.Contains(labelPart, StringComparison.Ordinal));

    [Fact]
    public async Task CategoriseAsync_AfterSync_CategorisesWithAggregatorThenMcc()
    {
        // Arrange
        await SyncAsync();

        // Act
        await CategoriseAsync();

        // Assert
        var stored = await StoredAsync();

        var salary = ByLabel(stored, "SALAIRE");                    // aggregator category "Salary"
        Assert.Equal(ReferenceData.CategoryIds.Salary, salary.CategoryId);
        Assert.Equal(CategorySource.Provider, salary.CategorySource);

        var pharmacy = ByLabel(stored, "PHARMACIE");                // no aggregator category, MCC 5912
        Assert.Equal(ReferenceData.CategoryIds.Health, pharmacy.CategoryId);
        Assert.Equal(CategorySource.Mcc, pharmacy.CategorySource);

        // Nothing identifies these yet: left for user rules, ML.NET and the AI model.
        Assert.Null(ByLabel(stored, "LOYER").CategorySource);
        Assert.Null(ByLabel(stored, "MARCHE BIO").CategorySource);
        Assert.Null(ByLabel(stored, "PAYPAL").CategorySource);
    }

    [Fact]
    public async Task CategoriseAsync_UserRuleAdded_CategorisesRemainingTransactions()
    {
        // Arrange
        await SyncAsync();
        await CategoriseAsync();
        var rule = new CategoryRule("LOYER SCI DUPONT", ReferenceData.CategoryIds.Housing);
        await using (var context = fixture.CreateContext())
        {
            context.CategoryRules.Add(rule);
            await context.SaveChangesAsync();
        }

        try
        {
            // Act
            await CategoriseAsync();

            // Assert
            var rent = ByLabel(await StoredAsync(), "LOYER");
            Assert.Equal(ReferenceData.CategoryIds.Housing, rent.CategoryId);
            Assert.Equal(CategorySource.Rule, rent.CategorySource);
        }
        finally
        {
            // Rules apply to every transaction in the shared database: never leave one behind.
            await using var cleanup = fixture.CreateContext();
            await cleanup.CategoryRules.Where(r => r.Id == rule.Id).ExecuteDeleteAsync();
        }
    }

    [Fact]
    public async Task CategoriseAsync_UserCategory_IsNeverOverwritten()
    {
        // Arrange: the user files a supermarket purchase under Restaurants (e.g. a ready meal).
        await SyncAsync();
        Guid correctedId;
        await using (var context = fixture.CreateContext())
        {
            var supermarket = await context.Transactions
                .FirstAsync(t => t.Provider == _providerName && t.Mcc == "5411");
            supermarket.SetUserCategory(ReferenceData.CategoryIds.Restaurants);
            await context.SaveChangesAsync();
            correctedId = supermarket.Id;
        }

        // Act
        await CategoriseAsync();
        await CategoriseAsync();

        // Assert
        var corrected = (await StoredAsync()).Single(t => t.Id == correctedId);
        Assert.Equal(ReferenceData.CategoryIds.Restaurants, corrected.CategoryId);
        Assert.Equal(CategorySource.User, corrected.CategorySource);
    }

    [Fact]
    public async Task CategoriseAsync_RunTwice_SecondRunChangesNothing()
    {
        // Arrange
        await SyncAsync();
        await CategoriseAsync();
        var before = (await StoredAsync()).ToDictionary(t => t.Id, t => (t.CategoryId, t.CategorySource));

        // Act
        await CategoriseAsync();

        // Assert
        var after = (await StoredAsync()).ToDictionary(t => t.Id, t => (t.CategoryId, t.CategorySource));
        Assert.Equal(before, after);
    }
}
