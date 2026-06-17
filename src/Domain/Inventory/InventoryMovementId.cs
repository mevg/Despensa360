namespace Despensa360.Domain.Inventory;

public readonly record struct InventoryMovementId(Guid Value)
{
    public static InventoryMovementId Create() => new(Guid.NewGuid());
}