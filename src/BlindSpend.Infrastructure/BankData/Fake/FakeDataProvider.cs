using System.Globalization;
using BlindSpend.Application.BankData;
using BlindSpend.Domain.Accounts;
using BlindSpend.Domain.Transactions;

namespace BlindSpend.Infrastructure.BankData.Fake;

// In-memory bank for demos and development: 90 days of realistic, deterministic data
// ending "today" according to the injected TimeProvider.
public class FakeDataProvider(TimeProvider timeProvider) : IBankDataProvider
{
    private const string CheckingAccountId = "fake-checking";
    private const string SavingsAccountId = "fake-savings";
    private const string Currency = "EUR";
    private const int HistoryDays = 90;
    private const int PendingDays = 3; // today and the 2 previous days are not booked yet

    private static readonly IReadOnlyList<ProviderAccount> Accounts =
    [
        new(CheckingAccountId, "Current account", Account.MaskIban("FR7630006000011234567890189"), Currency),
        new(SavingsAccountId, "Savings account", Account.MaskIban("FR7630006000019876543210123"), Currency),
    ];

    // Card merchants for daily spending. Some have no MCC and no category on purpose:
    // they exercise the later steps of the chain (rules, ML.NET, and the AI from the merchant name).
    private static readonly CardMerchant[] CardMerchants =
    [
        new("CARREFOUR", "Carrefour", "5411", "Groceries", 8m, 95m),
        new("MONOPRIX", "Monoprix", "5411", "Groceries", 5m, 60m),
        new("BOULANGERIE PAUL", "Paul", "5462", null, 2m, 12m),
        new("LE PETIT BISTRO", "Le Petit Bistro", "5812", "Restaurants", 15m, 60m),
        new("MCDONALDS", "McDonald's", "5814", "Restaurants", 7m, 18m),
        new("SNCF", "SNCF", "4112", "Transport", 15m, 120m),
        new("RATP", "RATP", "4111", "Transport", 2m, 20m),
        new("TOTALENERGIES", "TotalEnergies", "5541", "Fuel", 40m, 80m),
        new("PHARMACIE CENTRALE", "Pharmacie Centrale", "5912", null, 4m, 35m),
        new("SQ *MARCHE BIO", "Marche Bio", null, null, 6m, 40m),
        new("PAYPAL *ONLINESHOP", "OnlineShop", null, null, 10m, 120m),
    ];

    public string Name => "Fake";

    public Task<IReadOnlyList<ProviderAccount>> GetAccountsAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult(Accounts);
    }

    public Task<IReadOnlyList<ProviderTransaction>> GetTransactionsAsync(
        string accountExternalId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (from > to)
        {
            throw new ArgumentException("Start date must be on or before end date.", nameof(from));
        }

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);

        var history = accountExternalId switch
        {
            CheckingAccountId => GenerateChecking(today),
            SavingsAccountId => GenerateSavings(today),
            _ => [],
        };

        IReadOnlyList<ProviderTransaction> result = history
            .Where(t => t.BookingDate >= from && t.BookingDate <= to)
            .ToList();

        return Task.FromResult(result);
    }

    private static List<ProviderTransaction> GenerateChecking(DateOnly today)
    {
        var builder = new HistoryBuilder("chk", today);

        foreach (var day in HistoryDates(today))
        {
            // One seed per calendar day: a given day always has the same transactions,
            // whatever "today" is, so a sync the next day finds the same external ids.
            // Never seed with string.GetHashCode(): it changes between process runs in .NET.
            var random = new Random(day.DayNumber);

            switch (day.Day)
            {
                case 1:
                    builder.Add(day, 2850.00m, "VIR SEPA SALAIRE ACME SAS", "ACME SAS", null, "Salary");
                    break;
                case 2:
                    builder.Add(day, -200.00m, "VIR VERS LIVRET A", null, null, "Transfers");
                    break;
                case 5:
                    builder.Add(day, -950.00m, "PRLV SEPA LOYER SCI DUPONT", null, null, null);
                    break;
                case 12:
                    builder.Add(day, -13.49m, "PRLV NETFLIX.COM", "Netflix", "4899", "Subscriptions");
                    break;
                case 15:
                    builder.Add(day, -19.99m, "PRLV FREE MOBILE", "Free Mobile", "4814", "Telecom");
                    break;
                case 20:
                    builder.Add(day, -64.30m, "PRLV EDF CLIENTS PARTICULIERS", "EDF", "4900", "Utilities");
                    break;
            }

            // One or two card payments every day.
            var purchases = random.Next(1, 3);
            for (var i = 0; i < purchases; i++)
            {
                var merchant = CardMerchants[random.Next(CardMerchants.Length)];
                var amount = -RandomAmount(random, merchant.MinAmount, merchant.MaxAmount);
                var label = $"CB {merchant.Label} {day.ToString("dd/MM", CultureInfo.InvariantCulture)}";
                builder.Add(day, amount, label, merchant.Name, merchant.Mcc, merchant.Category);
            }
        }

        return builder.Transactions;
    }

    private static List<ProviderTransaction> GenerateSavings(DateOnly today)
    {
        var builder = new HistoryBuilder("sav", today);

        foreach (var day in HistoryDates(today))
        {
            if (day.Day == 2)
            {
                builder.Add(day, 200.00m, "VIR DEPUIS COMPTE COURANT", null, null, "Transfers");
            }
        }

        return builder.Transactions;
    }

    // Oldest to newest, ending today.
    private static IEnumerable<DateOnly> HistoryDates(DateOnly today)
    {
        for (var offset = HistoryDays - 1; offset >= 0; offset--)
        {
            yield return today.AddDays(-offset);
        }
    }

    // Random amount in cents, so there are never more than 2 decimals.
    private static decimal RandomAmount(Random random, decimal min, decimal max) =>
        random.Next((int)(min * 100), (int)(max * 100) + 1) / 100m;

    private sealed record CardMerchant(
        string Label, string? Name, string? Mcc, string? Category, decimal MinAmount, decimal MaxAmount);

    // Builds transactions with stable external ids and the right status for their date.
    private sealed class HistoryBuilder(string prefix, DateOnly today)
    {
        private DateOnly _currentDay;
        private int _indexInDay;

        public List<ProviderTransaction> Transactions { get; } = [];

        public void Add(DateOnly day, decimal amount, string rawLabel, string? merchant, string? mcc, string? category)
        {
            if (day != _currentDay)
            {
                _currentDay = day;
                _indexInDay = 0;
            }

            var isPending = day > today.AddDays(-PendingDays);

            Transactions.Add(new ProviderTransaction(
                // Date + position in the day: the same transaction keeps its id from one sync to the next.
                ExternalId: $"fake-{prefix}-{day.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}-{++_indexInDay:D2}",
                Amount: amount,
                Currency: Currency,
                BookingDate: day,
                ValueDate: isPending ? null : day, // the bank sets the value date once booked
                RawLabel: rawLabel,
                Merchant: merchant,
                Mcc: mcc,
                ProviderCategory: category,
                Status: isPending ? TransactionStatus.Pending : TransactionStatus.Booked));
        }
    }
}
