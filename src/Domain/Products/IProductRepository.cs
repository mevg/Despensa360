namespace Despensa360.Domain.Products;

public interface IProductRepository
{
    Task<bool> ExistsAsync(ProductId productId, CancellationToken cancellationToken);
}