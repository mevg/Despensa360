using Despensa360.Domain.Products;

namespace Despensa360.Infrastructure.Persistence.Repositories;

public class ProductRepository : IProductRepository
{
    public Task<bool> ExistsAsync(ProductId productId, CancellationToken cancellationToken)
    {
        return Task.FromResult(true);
    }
}