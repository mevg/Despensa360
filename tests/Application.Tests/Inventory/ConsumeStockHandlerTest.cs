namespace Despensa360.Application.Tests.Inventory;

[TestSubject(typeof(ConsumeStockHandler))]
public class ConsumeStockHandlerTest
{
 private readonly IInventoryRepository _inventoryRepository = Substitute.For<IInventoryRepository>();
    private readonly ConsumeStockHandler _handler;
    private readonly InventoryItem _item;
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    public ConsumeStockHandlerTest()
    {
        _handler = new(_inventoryRepository, _unitOfWork);
        var productId = Guid.Parse("c11eaa40-0437-4e0b-bd02-cf7731c2fc25");
        var locationId = Guid.Parse("d3ab178f-e9dd-4b60-ad83-fc11ce8b50a1");
        var unitId = Guid.Parse("2aa8745e-ecfc-47ad-8317-cab275fb4b1c");
        var quantity =  3;
        var minimumQuantity =  1;
        var expirationDate =  new DateOnly(2026, 7, 1);
        var notes = "this is a note.";
        _item = InventoryItem.Create(
            new ProductId(productId),
            new  LocationId(locationId),
            Quantity.Create(quantity, new UnitId(unitId)),
            Quantity.Create(minimumQuantity, new UnitId(unitId)),
            expirationDate, 
            notes);
    }

    [Fact]
    public async Task Handle_Should_Update_Inventory_Item()
    {
        var inventoryId =  Guid.Parse("901ef38a-a677-4092-8c18-784673204674");
        // var unitId = Guid.Parse("97743927-f96e-44b3-95a2-ce5beab3484b");
        var unitId = Guid.Parse("2aa8745e-ecfc-47ad-8317-cab275fb4b1c");
        
        _  = _inventoryRepository.GetById(new InventoryId(inventoryId), Arg.Any<CancellationToken>())
            .Returns(_item);

        var command = new ConsumeStockCommand(inventoryId, 1.0m, unitId, "this is a reason.");
        await _handler.Handle(command);
        _item.Quantity.ShouldBe(Quantity.Create(2.0m, new UnitId(unitId)));
        
        _item.Movements.ShouldContain(m =>
            m.Type == MovementType.Out &&
            m.Quantity == Quantity.Create(1.0m, new UnitId(unitId)) &&
            m.Reason == "this is a reason.");
        
        _ = _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }
    
    [Fact]
    public async Task Handle_Should_Throw_When_Inventory_Item_Does_Not_Exist()
    {
        var inventoryId =  Guid.Parse("901ef38a-a677-4092-8c18-784673204674");
        // var unitId = Guid.Parse("97743927-f96e-44b3-95a2-ce5beab3484b");
        var unitId = Guid.Parse("2aa8745e-ecfc-47ad-8317-cab275fb4b1c");
        
        _  = _inventoryRepository.GetById(new InventoryId(inventoryId), Arg.Any<CancellationToken>())
            .Returns((InventoryItem?)null);

        var command = new ConsumeStockCommand(inventoryId, 3.0m, unitId, "this is a reason.");
        var action = async () => await _handler.Handle(command, CancellationToken.None).ConfigureAwait(false);
        
        var exception = await action.ShouldThrowAsync<NotFoundException>();
        
        exception.Message.ShouldBe("Inventory item not found");
        
        _ = _unitOfWork
            .DidNotReceive()
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}