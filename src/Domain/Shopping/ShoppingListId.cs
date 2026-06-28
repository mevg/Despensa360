namespace Despensa360.Domain.Shopping;

public readonly record struct ShoppingListId(Guid Value)
{
    public static ShoppingListId Create() => new(Guid.NewGuid());
}
