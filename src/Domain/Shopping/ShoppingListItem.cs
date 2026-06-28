namespace Despensa360.Domain.Shopping;

public class ShoppingListItem : Entity<ShoppingListItemId>
{
    private ShoppingListItem(
        ShoppingListItemId id,
        ShoppingListId shoppingListId,
        ProductId productId,
        Quantity quantity,
        bool isChecked,
        string? notes)
        : base(id)
    {
        ShoppingListId = shoppingListId;
        ProductId = productId;
        Quantity = quantity;
        IsChecked = isChecked;
        Notes = notes;
    }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    protected ShoppingListItem() : base(default!) { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    public ShoppingListId ShoppingListId { get; private set; }
    public ProductId ProductId { get; private set; }
    public Quantity Quantity { get; private set; }
    public bool IsChecked { get; private set; }
    public string? Notes { get; private set; }

    public static ShoppingListItem Create(
        ShoppingListId shoppingListId,
        ProductId productId,
        Quantity quantity,
        string? notes
        )
    {
        return new ShoppingListItem(
            ShoppingListItemId.Create(),
            shoppingListId,
            productId,
            quantity,
            false,
            notes
        );
    }

    public void Check()
    {
        IsChecked = true;
    }

    public void Uncheck()
    {
        IsChecked = false;
    }

    public void UpdateQuantity(Quantity quantity)
    {
        Quantity = quantity;
    }

    public void UpdateNotes(string? notes)
    {
        Notes = notes;
    }
}
