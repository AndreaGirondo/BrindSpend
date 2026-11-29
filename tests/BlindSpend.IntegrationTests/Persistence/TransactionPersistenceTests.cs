using BlindSpend.Domain.Categories;
using BlindSpend.Domain.Transactions;
using Microsoft.EntityFrameworkCore;

namespace BlindSpend.IntegrationTests.Persistence;

[Collection(PostgresCollection.Name)]
public class TransactionPersistenceTests(PostgresFixture fixture)
{
    private async Task<Guid> SaveAccountAsync()
    {
        await using var context = fixture.CreateContext();
        var account = TestData.Account();
        context.Accounts.Add(account);
        await context.SaveChangesAsync();
        return account.Id;
    }

    [Fact]
    public async Task SaveChanges_NewTransaction_PreservesAllProperties()
    {
        // Arrange
        var accountId = await SaveAccountAsync();
        var transaction = TestData.Transaction(accountId, amount: -1234.56m, status: TransactionStatus.Pending);

        // Act
        await using (var context = fixture.CreateContext())
        {
            context.Transactions.Add(transaction);
            await context.SaveChangesAsync();
        }

        // Assert: reload from a fresh context, so the value really comes from the database.
        await using var readContext = fixture.CreateContext();
        var saved = await readContext.Transactions.SingleAsync(t => t.Id == transaction.Id);
        Assert.Equal(accountId, saved.AccountId);
        Assert.Equal(transaction.Provider, saved.Provider);
        Assert.Equal(transaction.ExternalId, saved.ExternalId);
        Assert.Equal(-1234.56m, saved.Amount);
        Assert.Equal("EUR", saved.Currency);
        Assert.Equal(transaction.BookingDate, saved.BookingDate);
        Assert.Equal(transaction.ValueDate, saved.ValueDate);
        Assert.Equal(transaction.RawLabel, saved.RawLabel);
        Assert.Equal(transaction.Merchant, saved.Merchant);
        Assert.Equal("5411", saved.Mcc);
        Assert.Equal(transaction.ProviderCategory, saved.ProviderCategory);
        Assert.Equal(TransactionStatus.Pending, saved.Status);
        Assert.Null(saved.CategoryId);
        Assert.Null(saved.CategorySource);
    }

    [Theory]
    [InlineData("0.01")]
    [InlineData("-12.345")]      // currencies with 3 decimals (e.g. BHD)
    [InlineData("99999999.9999")]
    public async Task SaveChanges_Amount_IsStoredExactly(string amountText)
    {
        // Arrange
        var amount = decimal.Parse(amountText, System.Globalization.CultureInfo.InvariantCulture);
        var transaction = TestData.Transaction(await SaveAccountAsync(), amount: amount);

        // Act
        await using (var context = fixture.CreateContext())
        {
            context.Transactions.Add(transaction);
            await context.SaveChangesAsync();
        }

        // Assert
        await using var readContext = fixture.CreateContext();
        var saved = await readContext.Transactions.SingleAsync(t => t.Id == transaction.Id);
        Assert.Equal(amount, saved.Amount);
    }

    [Fact]
    public async Task SaveChanges_UserCategory_IsPreserved()
    {
        // Arrange
        var category = new Category("Groceries");
        var transaction = TestData.Transaction(await SaveAccountAsync());
        transaction.SetUserCategory(category.Id);

        // Act
        await using (var context = fixture.CreateContext())
        {
            context.Categories.Add(category);
            context.Transactions.Add(transaction);
            await context.SaveChangesAsync();
        }

        // Assert
        await using var readContext = fixture.CreateContext();
        var saved = await readContext.Transactions.SingleAsync(t => t.Id == transaction.Id);
        Assert.Equal(category.Id, saved.CategoryId);
        Assert.Equal(CategorySource.User, saved.CategorySource);
    }

    [Fact]
    public async Task SaveChanges_EnumColumns_AreStoredAsText()
    {
        // Arrange
        var category = new Category("Transport");
        var transaction = TestData.Transaction(await SaveAccountAsync(), status: TransactionStatus.Booked);
        transaction.AssignCategory(category.Id, CategorySource.Mcc);

        await using (var context = fixture.CreateContext())
        {
            context.Categories.Add(category);
            context.Transactions.Add(transaction);
            await context.SaveChangesAsync();
        }

        // Act: read the raw column values, bypassing the EF Core enum conversion.
        await using var readContext = fixture.CreateContext();
        var status = await readContext.Database
            .SqlQuery<string>($"""SELECT "Status" AS "Value" FROM "Transactions" WHERE "Id" = {transaction.Id}""")
            .SingleAsync();
        var source = await readContext.Database
            .SqlQuery<string>($"""SELECT "CategorySource" AS "Value" FROM "Transactions" WHERE "Id" = {transaction.Id}""")
            .SingleAsync();

        // Assert
        Assert.Equal("Booked", status);
        Assert.Equal("Mcc", source);
    }

    [Fact]
    public async Task SaveChanges_DuplicateProviderAndExternalId_ThrowsDbUpdateException()
    {
        // Arrange
        var accountId = await SaveAccountAsync();
        var externalId = TestData.UniqueId();

        await using (var context = fixture.CreateContext())
        {
            context.Transactions.Add(TestData.Transaction(accountId, externalId: externalId));
            await context.SaveChangesAsync();
        }

        // Act
        await using var secondContext = fixture.CreateContext();
        secondContext.Transactions.Add(TestData.Transaction(accountId, externalId: externalId));
        var act = () => secondContext.SaveChangesAsync();

        // Assert: the unique index is the last line of defence against double imports.
        await Assert.ThrowsAsync<DbUpdateException>(act);
    }

    [Fact]
    public async Task SaveChanges_SameExternalIdFromAnotherProvider_Succeeds()
    {
        // Arrange
        var accountId = await SaveAccountAsync();
        var externalId = TestData.UniqueId();

        // Act
        await using (var context = fixture.CreateContext())
        {
            context.Transactions.Add(TestData.Transaction(accountId, provider: "Fake", externalId: externalId));
            context.Transactions.Add(TestData.Transaction(accountId, provider: "Tink", externalId: externalId));
            await context.SaveChangesAsync();
        }

        // Assert
        await using var readContext = fixture.CreateContext();
        var count = await readContext.Transactions.CountAsync(t => t.ExternalId == externalId);
        Assert.Equal(2, count);
    }

    [Fact]
    public async Task SaveChanges_UnknownAccountId_ThrowsDbUpdateException()
    {
        // Arrange
        await using var context = fixture.CreateContext();
        context.Transactions.Add(TestData.Transaction(Guid.CreateVersion7()));

        // Act
        var act = () => context.SaveChangesAsync();

        // Assert
        await Assert.ThrowsAsync<DbUpdateException>(act);
    }
}
