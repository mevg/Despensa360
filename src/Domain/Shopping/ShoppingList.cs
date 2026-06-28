namespace Despensa360.Domain.Shopping;

public class ShoppingList : AggregateRoot<ShoppingListId>
{
    public string Name { get; private set; }
    public ShoppingListStatus Status { get; private set; }
    private readonly List<ShoppingListItem> _items = [];
    public IReadOnlyCollection<ShoppingListItem> Items => _items.AsReadOnly();

    private ShoppingList(
        ShoppingListId id,
        string name,
        ShoppingListStatus status)
        : base(id)
    {
        Name = name;
        Status = status;
    }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    protected ShoppingList() : base(default!) { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    public static ShoppingList Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Name is required.");
        }
        return new ShoppingList(
            ShoppingListId.Create(),
            name,
            ShoppingListStatus.Draft
        );
    }

    public void AddItem(ProductId productId, Quantity quantity, string? notes)
    {
        EnsureCanBeModified();

        if (quantity.Value == 0)
        {
            throw new DomainException("Cannot add an item if the quantity is 0.");
        }
        if (_items.Any(i => i.ProductId == productId &&
            i.Quantity.UnitId == quantity.UnitId))
        {
            var item = _items.First(i => i.ProductId == productId);
            var newQuantity = item.Quantity.Add(quantity);
            item.UpdateQuantity(newQuantity);
        }
        else
        {
            _items.Add(ShoppingListItem.Create(
                Id,
                productId,
                quantity,
                notes
            ));
        }
    }

    public void RemoveItem(ShoppingListItemId itemId)
    {
        EnsureCanBeModified();
        EnsureItem(itemId);
        var item = GetItem(itemId);
        _ = _items.Remove(item);
    }

    public void CheckItem(ShoppingListItemId itemId)
    {
        EnsureCanBeModified();
        EnsureItem(itemId);
        var item = GetItem(itemId);
        if (item.IsChecked)
        {
            throw new DomainException("Item already checked");
        }

        item.Check();
    }

    public void UncheckItem(ShoppingListItemId itemId)
    {
        EnsureCanBeModified();
        EnsureItem(itemId);
        var item = GetItem(itemId);
        if (!item.IsChecked)
        {
            throw new DomainException("Item already unchecked");
        }

        item.Uncheck();
    }

    public void Complete()
    {
        if (_items.Count == 0)
        {
            throw new DomainException("Cannot complete an empty shopping list.");
        }

        if (_items.Any(i => !i.IsChecked))
        {
            throw new DomainException("Cannot complete with unchecked items.");
        }
        Status = ShoppingListStatus.Completed;
    }

    public void Cancel()
    {
        Status = ShoppingListStatus.Cancelled;
    }

    public void Activate()
    {
        EnsureCanBeModified();
        Status = ShoppingListStatus.Active;
    }

    private ShoppingListItem GetItem(ShoppingListItemId itemId)
    {
        var item = _items.FirstOrDefault(i => i.Id == itemId) ?? throw new DomainException("Item does not exist.");
        return item;
    }

    private void EnsureItem(ShoppingListItemId itemId)
    {
        if (!_items.Any(i => i.Id == itemId))
        {
            throw new DomainException("Item does not exists.");
        }
    }

    private void EnsureCanBeModified()
    {
        if (Status is ShoppingListStatus.Completed or ShoppingListStatus.Cancelled)
        {
            throw new DomainException("Cannot modify a completed or cancelled shopping list.");
        }
    }
}
