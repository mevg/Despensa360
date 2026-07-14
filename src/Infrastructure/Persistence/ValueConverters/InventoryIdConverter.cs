namespace Despensa360.Infrastructure.Persistence.ValueConverters;

public sealed class InventoryIdConverter : ValueConverter<InventoryId, Guid>
{
    public InventoryIdConverter()
        : base(id => id.Value,
            value => new InventoryId(value))
    {
    }
}