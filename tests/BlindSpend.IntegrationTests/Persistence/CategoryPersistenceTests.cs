using BlindSpend.Domain.Categories;
using Microsoft.EntityFrameworkCore;

namespace BlindSpend.IntegrationTests.Persistence;

[Collection(PostgresCollection.Name)]
public class CategoryPersistenceTests(PostgresFixture fixture)
{
    [Fact]
    public async Task SaveChanges_CategoryWithParent_PreservesParentId()
    {
        // Arrange
        var parent = new Category("Food");
        var child = new Category("Restaurants", parent.Id);

        // Act
        await using (var context = fixture.CreateContext())
        {
            context.Categories.AddRange(parent, child);
            await context.SaveChangesAsync();
        }

        // Assert
        await using var readContext = fixture.CreateContext();
        var saved = await readContext.Categories.SingleAsync(c => c.Id == child.Id);
        Assert.Equal("Restaurants", saved.Name);
        Assert.Equal(parent.Id, saved.ParentId);
    }

    [Fact]
    public async Task SaveChanges_UnknownParentId_ThrowsDbUpdateException()
    {
        // Arrange
        await using var context = fixture.CreateContext();
        context.Categories.Add(new Category("Orphan", Guid.CreateVersion7()));

        // Act
        var act = () => context.SaveChangesAsync();

        // Assert
        await Assert.ThrowsAsync<DbUpdateException>(act);
    }

    [Fact]
    public async Task SaveChanges_CategoryRule_PreservesNormalisedPattern()
    {
        // Arrange
        var category = new Category("Groceries");
        var rule = new CategoryRule("  carrefour ", category.Id);

        // Act
        await using (var context = fixture.CreateContext())
        {
            context.Categories.Add(category);
            context.CategoryRules.Add(rule);
            await context.SaveChangesAsync();
        }

        // Assert
        await using var readContext = fixture.CreateContext();
        var saved = await readContext.CategoryRules.SingleAsync(r => r.Id == rule.Id);
        Assert.Equal("CARREFOUR", saved.Pattern);
        Assert.Equal(category.Id, saved.CategoryId);
    }

    [Fact]
    public async Task SaveChanges_MccMapping_IsFoundByMcc()
    {
        // Arrange
        var category = new Category("Groceries");

        // Act
        await using (var context = fixture.CreateContext())
        {
            context.Categories.Add(category);
            context.MccMappings.Add(new MccMapping("9401", category.Id));
            await context.SaveChangesAsync();
        }

        // Assert
        await using var readContext = fixture.CreateContext();
        var saved = await readContext.MccMappings.FindAsync("9401");
        Assert.NotNull(saved);
        Assert.Equal(category.Id, saved.CategoryId);
    }

    [Fact]
    public async Task SaveChanges_DuplicateMcc_ThrowsDbUpdateException()
    {
        // Arrange: this test owns MCC 9402 (no other test uses it).
        var category = new Category("Transport");

        await using (var context = fixture.CreateContext())
        {
            context.Categories.Add(category);
            context.MccMappings.Add(new MccMapping("9402", category.Id));
            await context.SaveChangesAsync();
        }

        // Act
        await using var secondContext = fixture.CreateContext();
        secondContext.MccMappings.Add(new MccMapping("9402", category.Id));
        var act = () => secondContext.SaveChangesAsync();

        // Assert: one MCC maps to exactly one category.
        await Assert.ThrowsAsync<DbUpdateException>(act);
    }
}
