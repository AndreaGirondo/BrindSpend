using BlindSpend.Application.Categorisation;
using BlindSpend.Application.Sync;
using BlindSpend.Domain.Categories;
using BlindSpend.Domain.Transactions;
using BlindSpend.Infrastructure.BankData.Fake;
using BlindSpend.Infrastructure.Categorisation;
using BlindSpend.Infrastructure.Persistence;
using BlindSpend.Infrastructure.Persistence.Repositories;
using BlindSpend.Infrastructure.Persistence.Seed;
using BlindSpend.IntegrationTests.Persistence;
using BlindSpend.IntegrationTests.TestDoubles;
using Microsoft.EntityFrameworkCore;

namespace BlindSpend.IntegrationTests.Sync;

// Level 4 with the real ML.NET model, trained from the database.
[Collection(PostgresCollection.Name)]
public class MlCategorisationEndToEndTests(PostgresFixture fixture)
{
    private static readonly DateOnly Today = new(2026, 11, 29);

    private readonly string _providerName = "Fake-" + TestData.UniqueId()[..8];

    [Fact]
    public async Task CategoriseAsync_UserCategorisedSomePayments_MlCategorisesTheSimilarOnes()
    {
        // Arrange: import, then the user files two online-shop payments under Shopping
        // without any rule, so only the model can generalise to the other ones.
        await using (var context = fixture.CreateContext())
        {
            var bank = new RenamedBankDataProvider(new FakeDataProvider(FixedTimeProvider.On(Today)), _providerName);
            await new SyncService(bank, new AccountRepository(context), new TransactionRepository(context), new UnitOfWork(context))
                .SyncAsync(Today.AddDays(-89), Today, CancellationToken.None);
        }

        List<Guid> shopPayments;
        await using (var context = fixture.CreateContext())
        {
            var payments = await context.Transactions
                .Where(t => t.Provider == _providerName && t.RawLabel.Contains("PAYPAL"))
                .OrderBy(t => t.BookingDate)
                .ToListAsync();
            Assert.True(payments.Count >= 4, "The fake bank should return several online-shop payments.");

            payments[0].SetUserCategory(ReferenceData.CategoryIds.Shopping);
            payments[1].SetUserCategory(ReferenceData.CategoryIds.Shopping);
            await context.SaveChangesAsync();
            shopPayments = payments.Skip(2).Select(t => t.Id).ToList();
        }

        // Act
        await using (var context = fixture.CreateContext())
        {
            await new CategorisationService(
                    new TransactionRepository(context),
                    new CategorisationDataRepository(context),
                    new MlCategoryClassifier(),
                    new NeverSuggestingAi(),
                    new UnitOfWork(context))
                .CategoriseAsync(CancellationToken.None);
        }

        // Assert
        await using var readContext = fixture.CreateContext();
        var others = await readContext.Transactions.Where(t => shopPayments.Contains(t.Id)).ToListAsync();
        Assert.All(others, t =>
        {
            Assert.Equal(ReferenceData.CategoryIds.Shopping, t.CategoryId);
            Assert.Equal(CategorySource.ML, t.CategorySource);
        });
    }
}
