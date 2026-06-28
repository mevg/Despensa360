namespace Despensa360.Domain.Shopping;

public readonly record struct ShoppingListItemId(Guid Value)
{
    public static ShoppingListItemId Create() => new(Guid.NewGuid());
}
