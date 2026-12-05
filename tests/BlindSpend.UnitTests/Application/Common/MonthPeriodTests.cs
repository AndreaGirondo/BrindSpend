using BlindSpend.Application.Common;

namespace BlindSpend.UnitTests.Application.Common;

public class MonthPeriodTests
{
    [Theory]
    [InlineData("2026-11", 2026, 11, 30)]
    [InlineData("2026-02", 2026, 2, 28)]
    [InlineData("2028-02", 2028, 2, 29)]   // leap year
    [InlineData(" 2026-12 ", 2026, 12, 31)]
    public void TryParse_ValidMonth_ReturnsFirstAndLastDay(string text, int year, int month, int lastDay)
    {
        // Act
        var parsed = MonthPeriod.TryParse(text, out var period);

        // Assert
        Assert.True(parsed);
        Assert.Equal(new DateOnly(year, month, 1), period.From);
        Assert.Equal(new DateOnly(year, month, lastDay), period.To);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("November")]
    [InlineData("2026-13")]
    [InlineData("2026-11-15")]
    [InlineData("11/2026")]
    public void TryParse_InvalidMonth_ReturnsFalse(string? text)
    {
        // Act & Assert
        Assert.False(MonthPeriod.TryParse(text, out _));
    }

    [Fact]
    public void Containing_AnyDay_ReturnsItsMonth()
    {
        // Act
        var period = MonthPeriod.Containing(new DateOnly(2026, 11, 29));

        // Assert
        Assert.Equal(new DateOnly(2026, 11, 1), period.From);
        Assert.Equal(new DateOnly(2026, 11, 30), period.To);
        Assert.Equal("2026-11", period.ToString());
    }
}
