namespace Despensa360.Infrastructure.Persistence.ValueConverters;

public sealed class UnitIdConverter : ValueConverter<UnitId, Guid>
{
    public UnitIdConverter()
        : base(id => id.Value,
            value => new UnitId(value))
    {
    }
}