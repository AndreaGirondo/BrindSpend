using Microsoft.EntityFrameworkCore;

namespace BlindSpend.IntegrationTests.Persistence;

[Collection(PostgresCollection.Name)]
public class AccountPersistenceTests(PostgresFixture fixture)
{
    [Fact]
    public async Task SaveChanges_NewAccount_PreservesAllProperties()
    {
        // Arrange
        var account = TestData.Account();

        // Act
        await using (var context = fixture.CreateContext())
        {
            context.Accounts.Add(account);
            await context.SaveChangesAsync();
        }

        // Assert
        await using var readContext = fixture.CreateContext();
        var saved = await readContext.Accounts.SingleAsync(a => a.Id == account.Id);
        Assert.Equal(account.Provider, saved.Provider);
        Assert.Equal(account.ExternalId, saved.ExternalId);
        Assert.Equal(account.Name, saved.Name);
        Assert.Equal("FR76 •••• 1234", saved.IbanMasked);
        Assert.Equal("EUR", saved.Currency);
    }

    [Fact]
    public async Task SaveChanges_DuplicateProviderAndExternalId_ThrowsDbUpdateException()
    {
        // Arrange
        var externalId = TestData.UniqueId();

        await using (var context = fixture.CreateContext())
        {
            context.Accounts.Add(TestData.Account(externalId: externalId));
            await context.SaveChangesAsync();
        }

        // Act
        await using var secondContext = fixture.CreateContext();
        secondContext.Accounts.Add(TestData.Account(externalId: externalId));
        var act = () => secondContext.SaveChangesAsync();

        // Assert
        await Assert.ThrowsAsync<DbUpdateException>(act);
    }
}
