using System.ComponentModel.DataAnnotations;
using System.Reflection;
using BlindSpend.Api.Contracts;
using BlindSpend.Api.Controllers;
using BlindSpend.Application.Persistence;
using BlindSpend.Domain.AiExchanges;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BlindSpend.UnitTests.Api.Controllers;

public class TransparencyLogControllerTests
{
    [Fact]
    public async Task GetLatest_Always_ReturnsWhatTheAiReceived()
    {
        // Arrange
        var log = new AiExchangeLog("Restaurants this month?", "GetSpending", """{"totalSpent":310}""",
            new DateTimeOffset(2026, 12, 4, 9, 0, 0, TimeSpan.Zero));
        var repository = new Mock<IAiExchangeLogRepository>();
        repository.Setup(r => r.GetLatestAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync([log]);
        var controller = new TransparencyLogController(repository.Object);

        // Act
        var response = await controller.GetLatest(10, CancellationToken.None);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(response.Result);
        var entry = Assert.Single(Assert.IsAssignableFrom<IReadOnlyList<TransparencyLogEntry>>(ok.Value));
        Assert.Equal(new TransparencyLogEntry(log.Id, log.CreatedAt, log.Question, log.FunctionCalled, log.PayloadSent), entry);
    }

    [Fact]
    public void GetLatest_TakeParameter_IsLimitedFrom1To200()
    {
        // Arrange
        var parameter = typeof(TransparencyLogController).GetMethod(nameof(TransparencyLogController.GetLatest))!
            .GetParameters().Single(p => p.Name == "take");

        // Act
        var range = parameter.GetCustomAttribute<RangeAttribute>();

        // Assert
        Assert.NotNull(range);
        Assert.Equal(1, range.Minimum);
        Assert.Equal(TransparencyLogController.MaxEntries, range.Maximum);
    }
}
