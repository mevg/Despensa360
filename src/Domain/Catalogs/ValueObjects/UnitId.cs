namespace Despensa360.Domain.Catalogs.ValueObjects;

public record struct UnitId(Guid Value)
{
    public static UnitId Create() => new(Guid.NewGuid());
}