namespace Despensa360.Domain.Products;

public class Product : AggregateRoot<ProductId>
{
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public CategoryId CategoryId { get; private set; }
    public UnitId DefaultUnitId { get; private set; }
    public bool IsPerishable { get; private set; }
    public int? ExpirationWarningDays { get; private set; }
    public bool IsActive { get; private set; } = true;
    private Product(
        ProductId id,
        string name,
        string? description,
        CategoryId categoryId,
        UnitId defaultUnitId,
        bool isPerishable,
        int? expirationWarningDays)
        : base(id)
    {
        Name = name;
        Description = description;
        CategoryId = categoryId;
        DefaultUnitId = defaultUnitId;
        IsPerishable = isPerishable;
        ExpirationWarningDays = expirationWarningDays;
    }

    public static Product Create(
        string name,
        string? description,
        CategoryId categoryId,
        UnitId defaultUnitId,
        bool isPerishable,
        int? expirationWarningDays)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new DomainException("Product name is required.");
        }

        return new(ProductId.Create(),
            name,
            description,
            categoryId,
            defaultUnitId,
            isPerishable,
            expirationWarningDays);
    }
}