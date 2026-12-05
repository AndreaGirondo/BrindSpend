using BlindSpend.Application.Persistence;
using BlindSpend.Application.Privacy;
using BlindSpend.Domain.AiExchanges;
using BlindSpend.UnitTests.TestDoubles;
using Moq;

namespace BlindSpend.UnitTests.Application.Privacy;

public class TransparencyLoggerTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 4, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task RecordAsync_Always_StoresTheExchangeWithTheCurrentTimeAndSaves()
    {
        // Arrange
        AiExchangeLog? stored = null;
        var repository = new Mock<IAiExchangeLogRepository>();
        repository.Setup(r => r.Add(It.IsAny<AiExchangeLog>())).Callback<AiExchangeLog>(log => stored = log);
        var unitOfWork = new Mock<IUnitOfWork>();
        var logger = new TransparencyLogger(repository.Object, unitOfWork.Object, new FixedTimeProvider(Now));

        // Act
        var id = await logger.RecordAsync("Question?", "GetSpending", """{"totalSpent":310}""", CancellationToken.None);

        // Assert
        Assert.NotNull(stored);
        Assert.Equal(id, stored.Id);
        Assert.Equal(Now, stored.CreatedAt);
        Assert.Equal("Question?", stored.Question);
        Assert.Equal("GetSpending", stored.FunctionCalled);
        Assert.Equal("""{"totalSpent":310}""", stored.PayloadSent);
        unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
