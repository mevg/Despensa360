namespace Despensa360.Domain.Inventory;

public readonly record struct InventoryId(Guid Value)
{
    public static InventoryId Create() => new(Guid.NewGuid());
}