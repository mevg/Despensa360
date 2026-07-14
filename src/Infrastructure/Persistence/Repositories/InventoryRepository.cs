namespace Despensa360.Infrastructure.Persistence.Repositories;

public class InventoryRepository(ApplicationDbContext context) : IInventoryRepository
{
    public async Task AddAsync(InventoryItem inventoryItem, CancellationToken cancellationToken = default)
    {
        await context.InventoryItems.AddAsync(inventoryItem, cancellationToken).ConfigureAwait(false);
    }

    public async Task<InventoryItem?> GetByIdAsync(InventoryId inventoryId, CancellationToken cancellationToken = default)
    {
        return await context.InventoryItems
            .FirstOrDefaultAsync(i => i.Id == inventoryId, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<IReadOnlyCollection<InventoryItem>> GetLowStockItemsAsync(CancellationToken cancellationToken = default)
    {
        return (await context.InventoryItems
            .Where(ii => ii.Quantity.Value <= ii.MinimumQuantity.Value)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false)).AsReadOnly();
    }

    public void Update(InventoryItem inventoryItem)
    {
        context.InventoryItems.Update(inventoryItem);
    }
}