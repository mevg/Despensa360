namespace Despensa360.Infrastructure.Persistence.ValueConverters;

public sealed class ProductIdConverter : ValueConverter<ProductId, Guid>
{
    public ProductIdConverter()
        : base(id => id.Value,
            value => new ProductId(value))
    {
    }
}