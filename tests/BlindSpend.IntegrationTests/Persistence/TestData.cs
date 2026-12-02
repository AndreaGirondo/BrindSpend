using BlindSpend.Domain.Accounts;
using BlindSpend.Domain.Transactions;

namespace BlindSpend.IntegrationTests.Persistence;

// Valid entities with unique external ids, so tests sharing one database never collide.
internal static class TestData
{
    public static string UniqueId() => Guid.NewGuid().ToString("N");

    public static Account Account(string provider = "Fake", string? externalId = null) =>
        new(provider, externalId ?? UniqueId(), "Current account", "FR76 •••• 1234", "EUR");

    public static Transaction Transaction(
        Guid accountId,
        string provider = "Fake",
        string? externalId = null,
        decimal amount = -42.50m,
        TransactionStatus status = TransactionStatus.Booked,
        DateOnly? bookingDate = null) =>
        new(
            accountId,
            provider,
            externalId ?? UniqueId(),
            amount,
            "EUR",
            bookingDate ?? new DateOnly(2026, 11, 28),
            new DateOnly(2026, 11, 29),
            "CB CARREFOUR 28/11",
            "Carrefour",
            "5411",
            "Groceries",
            status);
}
