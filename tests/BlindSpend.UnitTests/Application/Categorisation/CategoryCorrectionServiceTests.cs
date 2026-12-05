using BlindSpend.Application.Categorisation;
using BlindSpend.Application.Persistence;
using BlindSpend.Domain.Categories;
using BlindSpend.Domain.Transactions;
using Moq;
using static BlindSpend.UnitTests.Application.Categorisation.CategorisationTestData;

namespace BlindSpend.UnitTests.Application.Categorisation;

public class CategoryCorrectionServiceTests
{
    // In-memory state behind the mocked repositories.
    private readonly List<Transaction> _transactions = [];
    private readonly List<CategoryRule> _rules = [];
    private readonly List<CategoryRule> _addedRules = [];
    private readonly List<string> _calls = []; // order of saves and re-runs

    private readonly Mock<ITransactionRepository> _transactionRepository = new();
    private readonly Mock<ICategoryRepository> _categoryRepository = new();
    private readonly Mock<ICategoryRuleRepository> _ruleRepository = new();
    private readonly Mock<ICategorisationDataRepository> _categorisationData = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public CategoryCorrectionServiceTests()
    {
        _transactionRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid id, CancellationToken _) => _transactions.FirstOrDefault(t => t.Id == id));
        _transactionRepository
            .Setup(r => r.GetUncategorisedAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => _transactions.Where(t => t.CategorySource is null).ToList())
            .Callback(() => _calls.Add("categorise"));
        _transactionRepository
            .Setup(r => r.GetTrainingSetAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        Guid[] known = [Groceries.Id, Restaurants.Id, Housing.Id, Banking.Id];
        _categoryRepository
            .Setup(r => r.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid id, CancellationToken _) => known.Contains(id));

        _ruleRepository
            .Setup(r => r.GetByPatternAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string pattern, CancellationToken _) => _rules.FirstOrDefault(r => r.Pattern == pattern));
        _ruleRepository
            .Setup(r => r.Add(It.IsAny<CategoryRule>()))
            .Callback<CategoryRule>(rule => { _rules.Add(rule); _addedRules.Add(rule); });

        _categorisationData
            .Setup(r => r.LoadAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => Data(rules: _rules));

        _unitOfWork
            .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Callback(() => _calls.Add("save"))
            .Returns(Task.CompletedTask);
    }

    private CategoryCorrectionService CreateService() =>
        new(
            _transactionRepository.Object,
            _categoryRepository.Object,
            _ruleRepository.Object,
            _unitOfWork.Object,
            new CategorisationService(_transactionRepository.Object, _categorisationData.Object, new Mock<ICategoryClassifier>().Object, new Mock<IAiCategorySuggester>().Object, _unitOfWork.Object));

    private Transaction Stored(string rawLabel = "CB SQ *MARCHE BIO 20/11")
    {
        var transaction = Transaction(rawLabel);
        _transactions.Add(transaction);
        return transaction;
    }

    private Task<CategoryCorrectionResult> CorrectAsync(Guid transactionId, Guid categoryId) =>
        CreateService().CorrectAsync(transactionId, categoryId, CancellationToken.None);

    // ---- Not found ----

    [Fact]
    public async Task CorrectAsync_UnknownTransaction_ReturnsTransactionNotFoundAndSavesNothing()
    {
        // Act
        var result = await CorrectAsync(Guid.CreateVersion7(), Groceries.Id);

        // Assert
        Assert.Equal(CorrectionOutcome.TransactionNotFound, result.Outcome);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CorrectAsync_UnknownCategory_ReturnsCategoryNotFoundAndLeavesTransactionUnchanged()
    {
        // Arrange
        var transaction = Stored();

        // Act
        var result = await CorrectAsync(transaction.Id, Guid.CreateVersion7());

        // Assert
        Assert.Equal(CorrectionOutcome.CategoryNotFound, result.Outcome);
        Assert.Null(transaction.CategorySource);
        Assert.Empty(_addedRules);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    // ---- Correction ----

    [Fact]
    public async Task CorrectAsync_ValidCorrection_SetsFinalUserCategory()
    {
        // Arrange
        var transaction = Stored();
        transaction.AssignCategory(Restaurants.Id, CategorySource.Mcc); // wrong automatic guess

        // Act
        var result = await CorrectAsync(transaction.Id, Groceries.Id);

        // Assert
        Assert.Equal(CorrectionOutcome.Corrected, result.Outcome);
        Assert.Equal(Groceries.Id, transaction.CategoryId);
        Assert.Equal(CategorySource.User, transaction.CategorySource);
    }

    [Fact]
    public async Task CorrectAsync_NoRuleForThisMerchantYet_CreatesRuleFromLabel()
    {
        // Arrange
        var transaction = Stored("CB SQ *MARCHE BIO 20/11");

        // Act
        var result = await CorrectAsync(transaction.Id, Groceries.Id);

        // Assert
        Assert.True(result.RuleCreated);
        var rule = Assert.Single(_addedRules);
        Assert.Equal("SQ *MARCHE BIO", rule.Pattern);
        Assert.Equal(Groceries.Id, rule.CategoryId);
    }

    [Fact]
    public async Task CorrectAsync_RuleAlreadyExistsForThisMerchant_UpdatesItInsteadOfAddingOne()
    {
        // Arrange: the user had filed this merchant under Restaurants, now under Groceries.
        var existing = new CategoryRule("SQ *MARCHE BIO", Restaurants.Id);
        _rules.Add(existing);
        var transaction = Stored("CB SQ *MARCHE BIO 20/11");

        // Act
        var result = await CorrectAsync(transaction.Id, Groceries.Id);

        // Assert
        Assert.False(result.RuleCreated);
        Assert.Empty(_addedRules);
        Assert.Equal(Groceries.Id, existing.CategoryId);
    }

    [Fact]
    public async Task CorrectAsync_LabelTooGenericForARule_CorrectsWithoutRule()
    {
        // Arrange
        var transaction = Stored("CB 20/11");

        // Act
        var result = await CorrectAsync(transaction.Id, Groceries.Id);

        // Assert
        Assert.Equal(CorrectionOutcome.Corrected, result.Outcome);
        Assert.False(result.RuleCreated);
        Assert.Empty(_addedRules);
        Assert.Equal(CategorySource.User, transaction.CategorySource);
    }

    // ---- Re-run of the chain ----

    [Fact]
    public async Task CorrectAsync_SimilarUncategorisedTransactions_AreCategorisedByTheNewRule()
    {
        // Arrange
        var corrected = Stored("CB SQ *MARCHE BIO 20/11");
        var sameMerchant = Stored("CB SQ *MARCHE BIO 27/11");
        var otherMerchant = Stored("CB PAYPAL *ONLINESHOP 21/11");

        // Act
        var result = await CorrectAsync(corrected.Id, Groceries.Id);

        // Assert
        Assert.Equal(1, result.OtherTransactionsCategorised);
        Assert.Equal(Groceries.Id, sameMerchant.CategoryId);
        Assert.Equal(CategorySource.Rule, sameMerchant.CategorySource);   // the rule, not the user
        Assert.Null(otherMerchant.CategorySource);
    }

    [Fact]
    public async Task CorrectAsync_Always_SavesCorrectionBeforeRunningTheChainAgain()
    {
        // Arrange
        var transaction = Stored();

        // Act
        await CorrectAsync(transaction.Id, Groceries.Id);

        // Assert: the new rule must be in the database before the chain reads the rules.
        Assert.Equal(["save", "categorise", "save"], _calls);
    }
}
