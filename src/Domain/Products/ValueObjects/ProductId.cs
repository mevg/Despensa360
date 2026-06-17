namespace Despensa360.Domain.Products.ValueObjects;

public readonly record struct ProductId(Guid Value)
{
    public static ProductId Create() => new(Guid.NewGuid());
}