namespace Despensa360.Domain.Inventory;

public class InventoryItem : AggregateRoot<InventoryId>
{
    private readonly List<InventoryMovement> _movements = [];
    private InventoryItem(
        InventoryId id,
        ProductId productId,
        LocationId locationId,
        Quantity quantity,
        Quantity minimumQuantity,
        DateOnly expirationDate,
        string? notes)
        : base(id)
    {
        ProductId = productId;
        LocationId = locationId;
        Quantity = quantity;
        MinimumQuantity = minimumQuantity;
        ExpirationDate = expirationDate;
        Notes = notes;
    }
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    protected InventoryItem() : base(default!) { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    public ProductId ProductId { get; private set; }
    public LocationId LocationId { get; private set; }
    public Quantity Quantity { get; private set; }
    public Quantity MinimumQuantity { get; private set; }
    public DateOnly? ExpirationDate { get; private set; }
    public string? Notes { get; set; }
    public IReadOnlyCollection<InventoryMovement> Movements => _movements.AsReadOnly();
    public static InventoryItem Create(
        ProductId productId,
        LocationId locationId,
        Quantity quantity,
        Quantity minimumQuantity,
        DateOnly expirationDate,
        string? notes
    )
    {
        EnsureSameUnit(quantity, minimumQuantity);

        var item = new InventoryItem(
            InventoryId.Create(),
            productId,
            locationId,
            quantity,
            minimumQuantity,
            expirationDate,
            notes);

        item.AddMovement(MovementType.Adjust, quantity, "Initial inventory quantity.");

        return item;
    }

    public void AddStock(Quantity quantity, string reason)
    {
        EnsureSameUnit(Quantity, quantity);
        EnsureReason(reason);

        Quantity = Quantity.Add(quantity);

        AddMovement(MovementType.In, quantity, reason);
    }

    public void Consume(Quantity quantity, string reason)
    {
        EnsureSameUnit(Quantity, quantity);
        EnsureReason(reason);

        if (quantity.Value > Quantity.Value)
        {
            throw new DomainException("Insufficient stock.");
        }

        Quantity = Quantity.Subtract(quantity);
        AddMovement(MovementType.Out, quantity, reason);
    }

    public void Adjust(Quantity newQuantity, string reason)
    {
        EnsureSameUnit(Quantity, newQuantity);
        EnsureReason(reason);

        Quantity = newQuantity;

        AddMovement(MovementType.Adjust, newQuantity, reason);
    }

    public void MoveTo(LocationId newLocationId, string reason)
    {
        EnsureReason(reason);

        if (newLocationId == LocationId)
        {
            return;
        }

        AddMovement(MovementType.Move, Quantity, reason);
    }

    public bool IsLowStock() =>
        Quantity.Value <= MinimumQuantity.Value;

    public bool IsExpired(DateOnly today) =>
        ExpirationDate.HasValue && ExpirationDate.Value < today;

    public bool IsExpiringSoon(DateOnly today, int warningDays)
    {
        if (!ExpirationDate.HasValue)
        {
            return false;
        }

        if (warningDays < 0)
        {
            throw new DomainException("Warning days cannot be negative.");
        }

        return ExpirationDate.Value <= today.AddDays(warningDays);
    }

    private void AddMovement(MovementType type, Quantity quantity, string reason)
    {
        _movements.Add(
            InventoryMovement.Create(
                Id,
                type,
                quantity,
                reason,
                DateTime.UtcNow
            )
        );
    }

    private static void EnsureSameUnit(Quantity current, Quantity incoming)
    {
        ArgumentNullException.ThrowIfNull(current);
        ArgumentNullException.ThrowIfNull(incoming);

        if (current.UnitId != incoming.UnitId)
        {
            throw new DomainException("Quantity unit does not match inventory unit.");
        }
    }
    private static void EnsureReason(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new DomainException("Movement reason is required");
        }
    }
}