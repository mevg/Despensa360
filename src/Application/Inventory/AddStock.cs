namespace Despensa360.Application.Inventory;

public record AddStockCommand(
    Guid InventoryId,
    decimal Quantity,
    Guid UnitId,
    string Reason) : ICommand;
    
public sealed class AddStockHandler(
    IInventoryRepository inventoryRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<AddStockCommand>
{
    public async Task Handle(AddStockCommand request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var inventoryId = new  InventoryId(request.InventoryId);
        
        var inventory = await inventoryRepository.GetById(inventoryId, cancellationToken).ConfigureAwait(false) 
            ?? throw new NotFoundException("Inventory item not found");
        
        inventory.AddStock(Quantity.Create(request.Quantity, new UnitId(request.UnitId)), request.Reason);
        
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}