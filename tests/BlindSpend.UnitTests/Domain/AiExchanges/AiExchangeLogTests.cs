using BlindSpend.Domain.AiExchanges;

namespace BlindSpend.UnitTests.Domain.AiExchanges;

public class AiExchangeLogTests
{
    private static readonly DateTimeOffset ValidCreatedAt = new(2026, 11, 28, 14, 30, 0, TimeSpan.Zero);

    // Valid by default: each test overrides only the value it checks.
    private static AiExchangeLog CreateLog(
        string question = "How much did I spend on restaurants this month?",
        string functionCalled = "GetSpending",
        string payloadSent = """{"category":"Restaurants","total":120}""",
        DateTimeOffset? createdAt = null)
        => new(question, functionCalled, payloadSent, createdAt ?? ValidCreatedAt);

    // ---- Valid input ----

    [Fact]
    public void Constructor_ValidArguments_SetsAllProperties()
    {
        // Act
        var log = CreateLog();

        // Assert
        Assert.Equal("How much did I spend on restaurants this month?", log.Question);
        Assert.Equal("GetSpending", log.FunctionCalled);
        Assert.Equal("""{"category":"Restaurants","total":120}""", log.PayloadSent);
        Assert.Equal(ValidCreatedAt, log.CreatedAt);
    }

    [Fact]
    public void Constructor_ValidArguments_GeneratesNonEmptyId()
    {
        // Act
        var log = CreateLog();

        // Assert
        Assert.NotEqual(Guid.Empty, log.Id);
    }

    [Fact]
    public void Constructor_NonUtcCreatedAt_StoresSameInstantInUtc()
    {
        // Arrange
        var parisTime = new DateTimeOffset(2026, 11, 28, 15, 30, 0, TimeSpan.FromHours(1));

        // Act
        var log = CreateLog(createdAt: parisTime);

        // Assert
        Assert.Equal(TimeSpan.Zero, log.CreatedAt.Offset);
        Assert.Equal(parisTime, log.CreatedAt); // DateTimeOffset equality compares the instant
    }

    [Fact]
    public void Constructor_EmptyPayload_IsAccepted()
    {
        // Act
        var log = CreateLog(payloadSent: "");

        // Assert
        Assert.Equal("", log.PayloadSent);
    }

    // ---- Invalid input ----

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankQuestion_ThrowsArgumentException(string? question)
    {
        // Arrange
        var act = () => CreateLog(question: question!);

        // Act
        var exception = Assert.ThrowsAny<ArgumentException>(act);

        // Assert
        Assert.Equal("question", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankFunctionCalled_ThrowsArgumentException(string? functionCalled)
    {
        // Arrange
        var act = () => CreateLog(functionCalled: functionCalled!);

        // Act
        var exception = Assert.ThrowsAny<ArgumentException>(act);

        // Assert
        Assert.Equal("functionCalled", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullPayload_ThrowsArgumentNullException()
    {
        // Arrange
        var act = () => CreateLog(payloadSent: null!);

        // Act
        var exception = Assert.Throws<ArgumentNullException>(act);

        // Assert
        Assert.Equal("payloadSent", exception.ParamName);
    }

    [Fact]
    public void Constructor_DefaultCreatedAt_ThrowsArgumentException()
    {
        // Arrange
        var act = () => new AiExchangeLog("Question?", "GetSpending", "{}", default);

        // Act
        var exception = Assert.Throws<ArgumentException>(act);

        // Assert
        Assert.Equal("createdAt", exception.ParamName);
    }
}
