namespace Despensa360.Application.Inventory;

public record ConsumeStockCommand(
    Guid InventoryId,
    decimal Quantity,
    Guid UnitId,
    string Reason) : ICommand;
    
public sealed class ConsumeStockHandler(
    IInventoryRepository inventoryRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<ConsumeStockCommand>
{
    public async Task Handle(ConsumeStockCommand request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var inventoryId = new  InventoryId(request.InventoryId);
        
        var inventory = await inventoryRepository.GetById(inventoryId, cancellationToken).ConfigureAwait(false) 
                        ?? throw new NotFoundException("Inventory item not found");
        
        inventory.Consume(Quantity.Create(request.Quantity, new UnitId(request.UnitId)), request.Reason);
        
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}