namespace Despensa360.Domain.Catalogs;

public interface IUnitRepository
{
    Task<bool> ExistsAsync(UnitId unitId, CancellationToken cancellationToken);
}