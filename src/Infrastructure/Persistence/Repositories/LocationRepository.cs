using Despensa360.Domain.Catalogs;

namespace Despensa360.Infrastructure.Persistence.Repositories;

public class LocationRepository : ILocationRepository
{
    public Task<bool> ExistsAsync(LocationId locationId, CancellationToken cancellationToken)
    {
        return Task.FromResult(true);
    }
}