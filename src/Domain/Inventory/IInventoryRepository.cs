namespace Despensa360.Domain.Inventory;

public interface IInventoryRepository
{
    Task AddAsync(InventoryItem inventoryItem, CancellationToken cancellationToken = default);
    Task<InventoryItem?> GetById(InventoryId inventoryId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<InventoryItem>> GetLowStockItemsAsync(CancellationToken cancellationToken =  default);
}