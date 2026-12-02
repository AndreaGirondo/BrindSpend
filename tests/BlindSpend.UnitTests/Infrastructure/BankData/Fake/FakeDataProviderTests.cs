using BlindSpend.Application.BankData;
using BlindSpend.Domain.Accounts;
using BlindSpend.Domain.Transactions;
using BlindSpend.Infrastructure.BankData.Fake;
using BlindSpend.UnitTests.TestDoubles;

namespace BlindSpend.UnitTests.Infrastructure.BankData.Fake;

public class FakeDataProviderTests
{
    private const string CheckingAccountId = "fake-checking";
    private const string SavingsAccountId = "fake-savings";

    private static readonly DateOnly Today = new(2026, 11, 29);
    private static readonly DateOnly NinetyDaysAgo = Today.AddDays(-90);

    private static FakeDataProvider CreateProvider(DateOnly? today = null)
    {
        var date = today ?? Today;
        var now = new DateTimeOffset(date.ToDateTime(new TimeOnly(10, 0)), TimeSpan.Zero);
        return new FakeDataProvider(new FixedTimeProvider(now));
    }

    private static Task<IReadOnlyList<ProviderTransaction>> GetLast90DaysAsync(
        FakeDataProvider provider, string accountExternalId = CheckingAccountId)
        => provider.GetTransactionsAsync(accountExternalId, NinetyDaysAgo, Today, CancellationToken.None);

    // ---- Name ----

    [Fact]
    public void Name_Always_ReturnsFake()
    {
        // Arrange
        var provider = CreateProvider();

        // Act
        var name = provider.Name;

        // Assert
        Assert.Equal("Fake", name);
    }

    // ---- GetAccountsAsync ----

    [Fact]
    public async Task GetAccountsAsync_Always_ReturnsCheckingAndSavingsAccounts()
    {
        // Arrange
        var provider = CreateProvider();

        // Act
        var accounts = await provider.GetAccountsAsync(CancellationToken.None);

        // Assert
        Assert.Equal(2, accounts.Count);
        Assert.Contains(accounts, a => a.ExternalId == CheckingAccountId);
        Assert.Contains(accounts, a => a.ExternalId == SavingsAccountId);
    }

    [Fact]
    public async Task GetAccountsAsync_Always_ReturnsAccountsValidForTheDomain()
    {
        // Arrange
        var provider = CreateProvider();

        // Act
        var accounts = await provider.GetAccountsAsync(CancellationToken.None);

        // Assert: the domain constructor validates the masked IBAN, currency and names.
        foreach (var account in accounts)
        {
            var exception = Record.Exception(() =>
                new Account(provider.Name, account.ExternalId, account.Name, account.IbanMasked, account.Currency));
            Assert.Null(exception);
        }
    }

    [Fact]
    public async Task GetAccountsAsync_CancelledToken_ThrowsOperationCanceledException()
    {
        // Arrange
        var provider = CreateProvider();
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        // Act
        var act = () => provider.GetAccountsAsync(cts.Token);

        // Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(act);
    }

    // ---- GetTransactionsAsync: content ----

    [Theory]
    [InlineData(CheckingAccountId)]
    [InlineData(SavingsAccountId)]
    public async Task GetTransactionsAsync_KnownAccount_ReturnsTransactions(string accountExternalId)
    {
        // Arrange
        var provider = CreateProvider();

        // Act
        var transactions = await GetLast90DaysAsync(provider, accountExternalId);

        // Assert
        Assert.NotEmpty(transactions);
    }

    [Fact]
    public async Task GetTransactionsAsync_CheckingAccount_ContainsAtLeast50Transactions()
    {
        // Arrange
        var provider = CreateProvider();

        // Act
        var transactions = await GetLast90DaysAsync(provider);

        // Assert
        Assert.True(transactions.Count >= 50, $"Expected at least 50 transactions, got {transactions.Count}.");
    }

    [Fact]
    public async Task GetTransactionsAsync_CheckingAccount_ContainsIncomeAndExpenses()
    {
        // Arrange
        var provider = CreateProvider();

        // Act
        var transactions = await GetLast90DaysAsync(provider);

        // Assert
        Assert.Contains(transactions, t => t.Amount > 0);
        Assert.Contains(transactions, t => t.Amount < 0);
    }

    [Fact]
    public async Task GetTransactionsAsync_CheckingAccount_ContainsSomeTransactionsWithoutMccOrCategory()
    {
        // Arrange
        var provider = CreateProvider();

        // Act
        var transactions = await GetLast90DaysAsync(provider);

        // Assert: needed to exercise the later steps of the categorisation chain.
        Assert.Contains(transactions, t => t.Mcc is null && t.ProviderCategory is null);
        Assert.Contains(transactions, t => t.Mcc is not null);
    }

    [Fact]
    public async Task GetTransactionsAsync_Always_ReturnsTransactionsValidForTheDomain()
    {
        // Arrange
        var provider = CreateProvider();
        var transactions = await GetLast90DaysAsync(provider);

        // Act & Assert: the domain constructor validates currency, MCC, label and status.
        foreach (var t in transactions)
        {
            var exception = Record.Exception(() => new Transaction(
                Guid.CreateVersion7(), provider.Name, t.ExternalId, t.Amount, t.Currency,
                t.BookingDate, t.ValueDate, t.RawLabel, t.Merchant, t.Mcc, t.ProviderCategory, t.Status));
            Assert.Null(exception);
        }
    }

    [Fact]
    public async Task GetTransactionsAsync_Always_ReturnsAmountsWithAtMostTwoDecimals()
    {
        // Arrange
        var provider = CreateProvider();

        // Act
        var transactions = await GetLast90DaysAsync(provider);

        // Assert
        Assert.All(transactions, t => Assert.Equal(Math.Round(t.Amount, 2), t.Amount));
    }

    [Fact]
    public async Task GetTransactionsAsync_Always_ReturnsUniqueExternalIdsAcrossAccounts()
    {
        // Arrange
        var provider = CreateProvider();

        // Act
        var checking = await GetLast90DaysAsync(provider, CheckingAccountId);
        var savings = await GetLast90DaysAsync(provider, SavingsAccountId);

        // Assert: (Provider, ExternalId) is the deduplication key.
        var ids = checking.Concat(savings).Select(t => t.ExternalId).ToList();
        Assert.Equal(ids.Count, ids.Distinct().Count());
    }

    // ---- GetTransactionsAsync: status ----

    [Fact]
    public async Task GetTransactionsAsync_RecentTransactions_ArePendingWithoutValueDate()
    {
        // Arrange
        var provider = CreateProvider();

        // Act
        var transactions = await GetLast90DaysAsync(provider);

        // Assert: last 3 days are pending, the bank has not set a value date yet.
        var recent = transactions.Where(t => t.BookingDate > Today.AddDays(-3)).ToList();
        Assert.NotEmpty(recent);
        Assert.All(recent, t =>
        {
            Assert.Equal(TransactionStatus.Pending, t.Status);
            Assert.Null(t.ValueDate);
        });
    }

    [Fact]
    public async Task GetTransactionsAsync_OlderTransactions_AreBooked()
    {
        // Arrange
        var provider = CreateProvider();

        // Act
        var transactions = await GetLast90DaysAsync(provider);

        // Assert
        var older = transactions.Where(t => t.BookingDate <= Today.AddDays(-3)).ToList();
        Assert.NotEmpty(older);
        Assert.All(older, t => Assert.Equal(TransactionStatus.Booked, t.Status));
    }

    // ---- GetTransactionsAsync: date filtering ----

    [Fact]
    public async Task GetTransactionsAsync_DateRange_ReturnsOnlyTransactionsInsideRangeInclusive()
    {
        // Arrange
        var provider = CreateProvider();
        var from = Today.AddDays(-30);
        var to = Today.AddDays(-10);

        // Act
        var transactions = await provider.GetTransactionsAsync(CheckingAccountId, from, to, CancellationToken.None);

        // Assert
        Assert.NotEmpty(transactions);
        Assert.All(transactions, t => Assert.InRange(t.BookingDate, from, to));
    }

    [Fact]
    public async Task GetTransactionsAsync_SingleDayRange_IncludesThatDay()
    {
        // Arrange
        var provider = CreateProvider();
        var all = await GetLast90DaysAsync(provider);
        var day = all.First().BookingDate;

        // Act
        var transactions = await provider.GetTransactionsAsync(CheckingAccountId, day, day, CancellationToken.None);

        // Assert
        Assert.NotEmpty(transactions);
        Assert.All(transactions, t => Assert.Equal(day, t.BookingDate));
    }

    [Fact]
    public async Task GetTransactionsAsync_RangeInTheFuture_ReturnsEmptyList()
    {
        // Arrange
        var provider = CreateProvider();

        // Act
        var transactions = await provider.GetTransactionsAsync(
            CheckingAccountId, Today.AddDays(1), Today.AddDays(30), CancellationToken.None);

        // Assert
        Assert.Empty(transactions);
    }

    [Fact]
    public async Task GetTransactionsAsync_FromAfterTo_ThrowsArgumentException()
    {
        // Arrange
        var provider = CreateProvider();

        // Act
        var act = () => provider.GetTransactionsAsync(CheckingAccountId, Today, Today.AddDays(-1), CancellationToken.None);

        // Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(act);
        Assert.Equal("from", exception.ParamName);
    }

    // ---- GetTransactionsAsync: edge cases ----

    [Fact]
    public async Task GetTransactionsAsync_UnknownAccount_ReturnsEmptyList()
    {
        // Arrange
        var provider = CreateProvider();

        // Act
        var transactions = await GetLast90DaysAsync(provider, "unknown-account");

        // Assert
        Assert.Empty(transactions);
    }

    [Fact]
    public async Task GetTransactionsAsync_CalledTwice_ReturnsSameData()
    {
        // Arrange
        var provider = CreateProvider();

        // Act
        var first = await GetLast90DaysAsync(provider);
        var second = await GetLast90DaysAsync(provider);

        // Assert: deterministic, records compare by value.
        Assert.Equal(first, second);
    }

    [Fact]
    public async Task GetTransactionsAsync_TwoProvidersSameDay_ReturnSameData()
    {
        // Arrange
        var first = CreateProvider();
        var second = CreateProvider();

        // Act
        var firstData = await GetLast90DaysAsync(first);
        var secondData = await GetLast90DaysAsync(second);

        // Assert
        Assert.Equal(firstData, secondData);
    }

    [Fact]
    public async Task GetTransactionsAsync_DifferentToday_ShiftsDataToEndOnThatDay()
    {
        // Arrange
        var otherToday = new DateOnly(2025, 3, 15);
        var provider = CreateProvider(otherToday);

        // Act
        var transactions = await provider.GetTransactionsAsync(
            CheckingAccountId, otherToday.AddDays(-90), otherToday, CancellationToken.None);

        // Assert: data follows the injected clock, never DateTime.Now.
        Assert.NotEmpty(transactions);
        Assert.All(transactions, t => Assert.True(t.BookingDate <= otherToday));
    }

    // ---- GetTransactionsAsync: stability over time (needed for deduplication) ----

    [Fact]
    public async Task GetTransactionsAsync_NextDay_KeepsSameTransactionsForOverlappingDays()
    {
        // Arrange
        var monday = CreateProvider(Today);
        var tuesday = CreateProvider(Today.AddDays(1));
        var overlapFrom = NinetyDaysAgo.AddDays(5);
        var overlapTo = Today.AddDays(-5);  // booked on both days

        // Act
        var first = await monday.GetTransactionsAsync(CheckingAccountId, overlapFrom, overlapTo, CancellationToken.None);
        var second = await tuesday.GetTransactionsAsync(CheckingAccountId, overlapFrom, overlapTo, CancellationToken.None);

        // Assert: same ids, amounts and labels, so a daily sync never creates duplicates.
        Assert.Equal(first, second);
    }

    [Fact]
    public async Task GetTransactionsAsync_DaysLater_PendingTransactionBecomesBookedWithSameId()
    {
        // Arrange
        var today = CreateProvider(Today);
        var threeDaysLater = CreateProvider(Today.AddDays(3));

        // Act
        var pendingToday = (await GetLast90DaysAsync(today)).Where(t => t.Status == TransactionStatus.Pending).ToList();
        var later = await threeDaysLater.GetTransactionsAsync(
            CheckingAccountId, NinetyDaysAgo, Today.AddDays(3), CancellationToken.None);

        // Assert
        Assert.NotEmpty(pendingToday);
        Assert.All(pendingToday, pending =>
        {
            var sameLater = Assert.Single(later, t => t.ExternalId == pending.ExternalId);
            Assert.Equal(TransactionStatus.Booked, sameLater.Status);
            Assert.Equal(pending.Amount, sameLater.Amount);
        });
    }

    [Fact]
    public async Task GetTransactionsAsync_CancelledToken_ThrowsOperationCanceledException()
    {
        // Arrange
        var provider = CreateProvider();
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        // Act
        var act = () => provider.GetTransactionsAsync(CheckingAccountId, NinetyDaysAgo, Today, cts.Token);

        // Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(act);
    }
}
