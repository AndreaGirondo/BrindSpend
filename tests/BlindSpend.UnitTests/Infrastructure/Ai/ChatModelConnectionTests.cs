using BlindSpend.Infrastructure.Ai;

namespace BlindSpend.UnitTests.Infrastructure.Ai;

public class ChatModelConnectionTests
{
    [Fact]
    public void TryParse_AspireConnectionString_ReturnsEndpointAndModel()
    {
        // Act
        var connection = ChatModelConnection.TryParse("Endpoint=http://localhost:11434;Model=llama3.2");

        // Assert
        Assert.NotNull(connection);
        Assert.Equal(new Uri("http://localhost:11434"), connection.Endpoint);
        Assert.Equal("llama3.2", connection.Model);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Endpoint=http://localhost:11434")]          // no model
    [InlineData("Model=llama3.2")]                          // no endpoint
    [InlineData("Endpoint=not a url;Model=llama3.2")]
    public void TryParse_IncompleteConnectionString_ReturnsNull(string? connectionString)
    {
        // Act
        var connection = ChatModelConnection.TryParse(connectionString);

        // Assert: the app then runs with AI disabled instead of failing at startup.
        Assert.Null(connection);
    }
}
