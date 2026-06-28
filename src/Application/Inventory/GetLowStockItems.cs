namespace Despensa360.Application.Inventory;

public sealed record LowStockItemResponse(
    Guid InventoryId,
    Guid ProductId,
    Guid LocationId,
    decimal Quantity,
    decimal MinimumQuantity,
    Guid UnitId,
    DateOnly? ExpirationDate,
    string? Notes);

public sealed record GetLowStockItemsQuery() : IQuery<IReadOnlyCollection<LowStockItemResponse>>;

public sealed class GetLowStockItemsHandler(IInventoryRepository inventoryRepository)
    : IQueryHandler<GetLowStockItemsQuery, IReadOnlyCollection<LowStockItemResponse>>
{
    public async Task<IReadOnlyCollection<LowStockItemResponse>> Handle(
        GetLowStockItemsQuery query,
        CancellationToken cancellationToken)
    {
        var items = await inventoryRepository.GetLowStockItemsAsync(cancellationToken).ConfigureAwait(false);

        return items
            .Select(item => new LowStockItemResponse(
                item.Id.Value,
                item.ProductId.Value,
                item.LocationId.Value,
                item.Quantity.Value,
                item.MinimumQuantity.Value,
                item.Quantity.UnitId.Value,
                item.ExpirationDate,
                item.Notes))
            .ToList().AsReadOnly();
    }
}