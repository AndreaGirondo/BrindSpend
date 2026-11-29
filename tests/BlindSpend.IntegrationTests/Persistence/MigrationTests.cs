using Microsoft.EntityFrameworkCore;

namespace BlindSpend.IntegrationTests.Persistence;

[Collection(PostgresCollection.Name)]
public class MigrationTests(PostgresFixture fixture)
{
    [Fact]
    public async Task Migrations_AppliedToDatabase_NoneArePending()
    {
        // Arrange
        await using var context = fixture.CreateContext();

        // Act
        var pending = await context.Database.GetPendingMigrationsAsync();

        // Assert
        Assert.Empty(pending);
    }

    [Fact]
    public void Model_ComparedToLastMigration_HasNoUnmigratedChanges()
    {
        // Arrange
        using var context = fixture.CreateContext();

        // Act
        var hasChanges = context.Database.HasPendingModelChanges();

        // Assert: fails if an entity or mapping changed without "dotnet ef migrations add".
        Assert.False(hasChanges);
    }
}
