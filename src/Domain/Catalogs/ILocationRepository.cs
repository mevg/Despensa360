namespace Despensa360.Domain.Catalogs;

public interface ILocationRepository
{
    Task<bool> ExistsAsync(LocationId locationId, CancellationToken cancellationToken);
}