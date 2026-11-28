namespace BlindSpend.Domain.Categories;

// A spending category, optionally nested under a parent (e.g. Food > Restaurants).
public class Category
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public Guid? ParentId { get; private set; } // null = top-level category

    public Category(string name, Guid? parentId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        EnsureValidParentId(parentId);

        Id = Guid.CreateVersion7();
        Name = name.Trim();
        ParentId = parentId;
    }

    public void SetParent(Guid? parentId)
    {
        EnsureValidParentId(parentId);

        if (parentId == Id)
        {
            throw new ArgumentException("A category cannot be its own parent.", nameof(parentId));
        }

        ParentId = parentId;
    }

    private static void EnsureValidParentId(Guid? parentId)
    {
        if (parentId == Guid.Empty)
        {
            throw new ArgumentException("Parent id cannot be empty.", nameof(parentId));
        }
    }
}
