namespace Despensa360.Application.Inventory;

public sealed record CreateInventoryItemCommand(
    string ProductId,
    string LocationId,
    decimal Quantity,
    string UnitId,
    decimal MinimumQuantity,
    DateOnly? ExpirationDate,
    string? Notes) : ICommand<InventoryId>;

public sealed class CreateInventoryItemHandler(
    IInventoryRepository inventoryRepository,
    IProductRepository productRepository,
    ILocationRepository locationRepository,
    IUnitRepository unitRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateInventoryItemCommand, InventoryId>
{
    public async Task<InventoryId> Handle(
        CreateInventoryItemCommand command,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command, nameof(command));
        var productId = new ProductId(Guid.Parse(command.ProductId));
        var locationId = new LocationId(Guid.Parse(command.LocationId));
        var unitId = new UnitId(Guid.Parse(command.UnitId));

        if (!await productRepository.ExistsAsync(productId, cancellationToken).ConfigureAwait(false))
        {
            throw new NotFoundException("Product was not found.");
        }

        if (!await locationRepository.ExistsAsync(locationId, cancellationToken).ConfigureAwait(false))
        {
            throw new NotFoundException("Location was not found.");
        }

        if (!await unitRepository.ExistsAsync(unitId, cancellationToken).ConfigureAwait(false))
        {
            throw new NotFoundException("Unit was not found.");
        }

        var inventoryItem = InventoryItem.Create(
            productId,
            locationId,
            Quantity.Create(command.Quantity, unitId),
            Quantity.Create(command.MinimumQuantity, unitId),
            command.ExpirationDate,
            command.Notes);

        await inventoryRepository.AddAsync(inventoryItem, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return inventoryItem.Id;
    }
}