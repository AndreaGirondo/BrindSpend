using BlindSpend.Domain.Categories;
using BlindSpend.Infrastructure.Persistence.Repositories;
using BlindSpend.Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;

namespace BlindSpend.IntegrationTests.Persistence;

[Collection(PostgresCollection.Name)]
public class CategorisationPersistenceTests(PostgresFixture fixture)
{
    // ---- Reference data inserted by the SeedReferenceData migration ----

    [Fact]
    public async Task LoadAsync_AfterMigrations_ContainsSeededCategoriesAndMccMappings()
    {
        // Arrange
        await using var context = fixture.CreateContext();
        var repository = new CategorisationDataRepository(context);

        // Act
        var data = await repository.LoadAsync(CancellationToken.None);

        // Assert
        Assert.Contains(data.Categories, c => c.Id == ReferenceData.CategoryIds.Groceries && c.Name == "Groceries");
        Assert.Contains(data.MccMappings, m => m.Mcc == "5411" && m.CategoryId == ReferenceData.CategoryIds.Groceries);
        Assert.Contains(data.MccMappings, m => m.Mcc == "5541" && m.CategoryId == ReferenceData.CategoryIds.Fuel);
    }

    [Fact]
    public async Task LoadAsync_SeededFuel_IsASubCategoryOfTransport()
    {
        // Arrange
        await using var context = fixture.CreateContext();

        // Act
        var fuel = await context.Categories.SingleAsync(c => c.Id == ReferenceData.CategoryIds.Fuel);

        // Assert
        Assert.Equal(ReferenceData.CategoryIds.Transport, fuel.ParentId);
    }

    [Fact]
    public async Task LoadAsync_NewUserRule_IsIncluded()
    {
        // Arrange
        var rule = new CategoryRule("RULE-" + TestData.UniqueId()[..8], ReferenceData.CategoryIds.Housing);
        await using (var context = fixture.CreateContext())
        {
            context.CategoryRules.Add(rule);
            await context.SaveChangesAsync();
        }

        try
        {
            await using var readContext = fixture.CreateContext();

            // Act
            var data = await new CategorisationDataRepository(readContext).LoadAsync(CancellationToken.None);

            // Assert
            Assert.Contains(data.Rules, r => r.Id == rule.Id);
        }
        finally
        {
            // Rules apply to every transaction in the shared database: never leave one behind.
            await using var cleanup = fixture.CreateContext();
            await cleanup.CategoryRules.Where(r => r.Id == rule.Id).ExecuteDeleteAsync();
        }
    }

    // ---- TransactionRepository.GetUncategorisedAsync ----

    [Fact]
    public async Task GetUncategorisedAsync_MixedTransactions_ReturnsOnlyUncategorisedOnes()
    {
        // Arrange
        var account = TestData.Account();
        var uncategorised = TestData.Transaction(account.Id);
        var categorised = TestData.Transaction(account.Id);
        categorised.AssignCategory(ReferenceData.CategoryIds.Groceries, CategorySource.Mcc);
        var userCategorised = TestData.Transaction(account.Id);
        userCategorised.SetUserCategory(ReferenceData.CategoryIds.Restaurants);

        await using (var context = fixture.CreateContext())
        {
            context.Accounts.Add(account);
            context.Transactions.AddRange(uncategorised, categorised, userCategorised);
            await context.SaveChangesAsync();
        }

        await using var readContext = fixture.CreateContext();

        // Act
        var found = await new TransactionRepository(readContext).GetUncategorisedAsync(CancellationToken.None);

        // Assert: other tests share the database, so only this account's transactions are checked.
        var ids = found.Where(t => t.AccountId == account.Id).Select(t => t.Id).ToList();
        Assert.Equal([uncategorised.Id], ids);
    }
}
