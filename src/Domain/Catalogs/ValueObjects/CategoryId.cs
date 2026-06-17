namespace Despensa360.Domain.Catalogs.ValueObjects;

public readonly record struct CategoryId(Guid Value)
{
    public static CategoryId Create() => new(Guid.NewGuid());
}