namespace Despensa360.Domain.Catalogs;

public class Category : Entity<CategoryId>
{
    public string Name { get; private set; }
    public CategoryId? ParentCategoryId { get; private set; }
    public bool IsActive { get; private set; } = true;
    private Category(CategoryId id, string name, CategoryId? parentCategoryId) : base(id)
    {
        Name = name;
        ParentCategoryId = parentCategoryId;
    }

    public static Category Create(string name, CategoryId? parentCateggoryId)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new DomainException("Category name is required.");
        }

        return new Category(
            CategoryId.Create(),
            name,
            parentCateggoryId);
    }

    public void SetInactive() => IsActive = false;
}