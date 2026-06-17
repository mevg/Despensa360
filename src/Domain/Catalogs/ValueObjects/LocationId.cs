namespace Despensa360.Domain.Catalogs.ValueObjects;

public readonly record struct LocationId(Guid Value)
{
    public static LocationId Create() => new(Guid.NewGuid());
}