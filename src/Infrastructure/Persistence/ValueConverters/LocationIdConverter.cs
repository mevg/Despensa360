namespace Despensa360.Infrastructure.Persistence.ValueConverters;

public sealed class LocationIdConverter : ValueConverter<LocationId, Guid>
{
    public LocationIdConverter()
        : base(id => id.Value,
            value => new LocationId(value))
    {
    }
}