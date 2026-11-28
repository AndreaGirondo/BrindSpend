using BlindSpend.Domain.Accounts;

namespace BlindSpend.UnitTests.Domain.Accounts;

public class AccountTests
{
    // Valid by default: each test overrides only the value it checks.
    private static Account CreateAccount(
        string provider = "Fake",
        string externalId = "acc-001",
        string name = "Current account",
        string ibanMasked = "FR76 •••• 1234",
        string currency = "EUR")
        => new(provider, externalId, name, ibanMasked, currency);

    // ---- Constructor: valid input ----

    [Fact]
    public void Constructor_ValidArguments_SetsAllProperties()
    {
        // Act
        var account = CreateAccount();

        // Assert
        Assert.Equal("Fake", account.Provider);
        Assert.Equal("acc-001", account.ExternalId);
        Assert.Equal("Current account", account.Name);
        Assert.Equal("FR76 •••• 1234", account.IbanMasked);
        Assert.Equal("EUR", account.Currency);
    }

    [Fact]
    public void Constructor_ValidArguments_GeneratesNonEmptyId()
    {
        // Act
        var account = CreateAccount();

        // Assert
        Assert.NotEqual(Guid.Empty, account.Id);
    }

    [Theory]
    [InlineData("FR76 •••• 1234")]
    [InlineData("DE89 •••• 3000")]
    [InlineData("GB29 •••• 6819")]
    public void Constructor_ValidMaskedIban_IsAccepted(string ibanMasked)
    {
        // Act
        var account = CreateAccount(ibanMasked: ibanMasked);

        // Assert
        Assert.Equal(ibanMasked, account.IbanMasked);
    }

    // ---- Constructor: invalid input ----

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankProvider_ThrowsArgumentException(string? provider)
    {
        // Arrange
        var act = () => CreateAccount(provider: provider!);

        // Act
        var exception = Assert.ThrowsAny<ArgumentException>(act);

        // Assert
        Assert.Equal("provider", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankExternalId_ThrowsArgumentException(string? externalId)
    {
        // Arrange
        var act = () => CreateAccount(externalId: externalId!);

        // Act
        var exception = Assert.ThrowsAny<ArgumentException>(act);

        // Assert
        Assert.Equal("externalId", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankName_ThrowsArgumentException(string? name)
    {
        // Arrange
        var act = () => CreateAccount(name: name!);

        // Act
        var exception = Assert.ThrowsAny<ArgumentException>(act);

        // Assert
        Assert.Equal("name", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("eur")]
    [InlineData("EU")]
    [InlineData("EURO")]
    public void Constructor_InvalidCurrency_ThrowsArgumentException(string? currency)
    {
        // Arrange
        var act = () => CreateAccount(currency: currency!);

        // Act
        var exception = Assert.ThrowsAny<ArgumentException>(act);

        // Assert
        Assert.Equal("currency", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("FR7630006000011234567890189")]   // full IBAN
    [InlineData("FR76 3000 6000 0112 3456 7890 189")]
    [InlineData("FR76 **** 1234")]                // wrong mask character
    [InlineData("fr76 •••• 1234")]                // lowercase country code
    [InlineData("FR76 •••• 12")]                  // too few trailing characters
    public void Constructor_InvalidMaskedIban_ThrowsArgumentException(string? ibanMasked)
    {
        // Arrange
        var act = () => CreateAccount(ibanMasked: ibanMasked!);

        // Act
        var exception = Assert.ThrowsAny<ArgumentException>(act);

        // Assert
        Assert.Equal("ibanMasked", exception.ParamName);
    }

    // ---- Privacy: a full IBAN never ends up in an error message ----

    [Fact]
    public void Constructor_FullIban_MessageDoesNotContainIban()
    {
        // Arrange
        const string fullIban = "FR7630006000011234567890189";
        var act = () => CreateAccount(ibanMasked: fullIban);

        // Act
        var exception = Assert.ThrowsAny<ArgumentException>(act);

        // Assert
        Assert.DoesNotContain(fullIban, exception.Message);
        Assert.DoesNotContain("0189", exception.Message);
    }

    // ---- MaskIban ----

    [Theory]
    [InlineData("FR7630006000011234567890189", "FR76 •••• 0189")]
    [InlineData("FR76 3000 6000 0112 3456 7890 189", "FR76 •••• 0189")]   // spaces ignored
    [InlineData("de89370400440532013000", "DE89 •••• 3000")]               // uppercased
    [InlineData("NO9386011117947", "NO93 •••• 7947")]                      // shortest IBAN (15)
    public void MaskIban_ValidIban_ReturnsMaskedFormat(string iban, string expected)
    {
        // Act
        var masked = Account.MaskIban(iban);

        // Assert
        Assert.Equal(expected, masked);
    }

    [Fact]
    public void MaskIban_ValidIban_ResultIsAcceptedByConstructor()
    {
        // Arrange
        var masked = Account.MaskIban("FR7630006000011234567890189");

        // Act
        var account = CreateAccount(ibanMasked: masked);

        // Assert
        Assert.Equal(masked, account.IbanMasked);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("FR76")]                               // too short
    [InlineData("FR761234")]                           // too short
    [InlineData("1234567890123456")]                   // no country code
    [InlineData("FR76300060000112345678901890000000000")] // too long (> 34)
    [InlineData("FR76300060000112345678901!9")]        // invalid character
    public void MaskIban_InvalidIban_ThrowsArgumentException(string? iban)
    {
        // Arrange
        var act = () => Account.MaskIban(iban!);

        // Act
        var exception = Assert.ThrowsAny<ArgumentException>(act);

        // Assert
        Assert.Equal("iban", exception.ParamName);
    }

    [Fact]
    public void MaskIban_InvalidIban_MessageDoesNotContainValue()
    {
        // Arrange
        const string invalidIban = "FR76300060000112345678901!9";
        var act = () => Account.MaskIban(invalidIban);

        // Act
        var exception = Assert.ThrowsAny<ArgumentException>(act);

        // Assert
        Assert.DoesNotContain(invalidIban, exception.Message);
    }
}
