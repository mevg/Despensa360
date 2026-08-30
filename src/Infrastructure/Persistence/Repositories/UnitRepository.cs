using Despensa360.Domain.Catalogs;

namespace Despensa360.Infrastructure.Persistence.Repositories;

public class UnitRepository : IUnitRepository
{
    public Task<bool> ExistsAsync(UnitId unitId, CancellationToken cancellationToken)
    {
        return Task.FromResult(true);
    }
}