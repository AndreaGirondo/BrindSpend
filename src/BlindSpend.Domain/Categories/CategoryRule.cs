namespace BlindSpend.Domain.Categories;

// User rule: a label containing Pattern goes to CategoryId (e.g. "CARREFOUR" -> Groceries).
public class CategoryRule
{
    public Guid Id { get; private set; }
    public string Pattern { get; private set; } // stored trimmed and uppercase
    public Guid CategoryId { get; private set; }

    public CategoryRule(string pattern, Guid categoryId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(pattern);

        if (categoryId == Guid.Empty)
        {
            throw new ArgumentException("Category id is required.", nameof(categoryId));
        }

        Id = Guid.CreateVersion7();
        Pattern = pattern.Trim().ToUpperInvariant();
        CategoryId = categoryId;
    }

    // Case-insensitive "contains". rawLabel is sensitive: never log it here.
    public bool Matches(string rawLabel)
    {
        ArgumentNullException.ThrowIfNull(rawLabel);

        return rawLabel.Contains(Pattern, StringComparison.OrdinalIgnoreCase);
    }
}
