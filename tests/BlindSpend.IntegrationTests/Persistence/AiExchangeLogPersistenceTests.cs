using BlindSpend.Domain.AiExchanges;
using Microsoft.EntityFrameworkCore;

namespace BlindSpend.IntegrationTests.Persistence;

[Collection(PostgresCollection.Name)]
public class AiExchangeLogPersistenceTests(PostgresFixture fixture)
{
    [Fact]
    public async Task SaveChanges_NewLog_PreservesPayloadExactly()
    {
        // Arrange
        const string payload = """{"category":"Restaurants","period":"2026-11","total":310}""";
        var log = new AiExchangeLog(
            "How much did I spend on restaurants this month?",
            "GetSpending",
            payload,
            new DateTimeOffset(2026, 11, 28, 14, 30, 0, TimeSpan.Zero));

        // Act
        await using (var context = fixture.CreateContext())
        {
            context.AiExchangeLogs.Add(log);
            await context.SaveChangesAsync();
        }

        // Assert: the transparency log must show exactly what the model received.
        await using var readContext = fixture.CreateContext();
        var saved = await readContext.AiExchangeLogs.SingleAsync(l => l.Id == log.Id);
        Assert.Equal(log.Question, saved.Question);
        Assert.Equal("GetSpending", saved.FunctionCalled);
        Assert.Equal(payload, saved.PayloadSent);
        Assert.Equal(log.CreatedAt, saved.CreatedAt);
    }

    [Fact]
    public async Task SaveChanges_NonUtcCreatedAt_IsStoredAsSameInstant()
    {
        // Arrange: PostgreSQL timestamptz only accepts UTC; the domain normalises it.
        var parisTime = new DateTimeOffset(2026, 11, 28, 15, 30, 0, TimeSpan.FromHours(1));
        var log = new AiExchangeLog("Question?", "GetSpending", "{}", parisTime);

        // Act
        await using (var context = fixture.CreateContext())
        {
            context.AiExchangeLogs.Add(log);
            await context.SaveChangesAsync();
        }

        // Assert
        await using var readContext = fixture.CreateContext();
        var saved = await readContext.AiExchangeLogs.SingleAsync(l => l.Id == log.Id);
        Assert.Equal(parisTime, saved.CreatedAt);
    }
}
