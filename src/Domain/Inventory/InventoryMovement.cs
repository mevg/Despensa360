namespace Despensa360.Domain.Inventory;

public class InventoryMovement : Entity<InventoryMovementId>
{
    private InventoryMovement(
        InventoryMovementId id,
        InventoryId inventoryId,
        MovementType type,
        Quantity quantity,
        string reason,
        DateTime createdAt)
        : base(id)
    {
        InventoryId = inventoryId;
        Type = type;
        Quantity = quantity;
        Reason = reason;
        CreatedAt = createdAt;
    }
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    protected InventoryMovement() : base(default!) { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    public InventoryId InventoryId { get; init; }
    public MovementType Type { get; init; }
    public Quantity Quantity { get; init; }
    public string Reason { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }

    public static InventoryMovement Create(
        InventoryId inventoryId,
        MovementType type,
        Quantity quantity,
        string reason,
        DateTime createdAt)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new DomainException("Movement reason is required");
        }

        return new(
            InventoryMovementId.Create(),
            inventoryId,
            type,
            quantity,
            reason,
            createdAt);
    }
}