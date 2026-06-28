namespace Despensa360.Application.Tests.Inventory;

[TestSubject(typeof(GetLowStockItemsHandler))]
public class GetLowStockItemsHandlerTest
{
    private readonly IInventoryRepository _inventoryRepository =  Substitute.For<IInventoryRepository>();
    private readonly GetLowStockItemsHandler _handler;

    public GetLowStockItemsHandlerTest()
    {
        _handler = new GetLowStockItemsHandler(_inventoryRepository);
    }
    
    [Fact]
    public async Task Handle_Should_Return_Low_Stock_Items()
    {
        var unitId = UnitId.Create();

        var item = InventoryItem.Create(
            ProductId.Create(),
            LocationId.Create(),
            Quantity.Create(0.5m, unitId),
            Quantity.Create(1m, unitId),
            null,
            "low stock");

        _ = _inventoryRepository
            .GetLowStockItemsAsync(Arg.Any<CancellationToken>())
            .Returns([item]);

        var result = await _handler.Handle(new GetLowStockItemsQuery(), CancellationToken.None);

        _ = result.ShouldHaveSingleItem();

        var response = result.Single();

        response.InventoryId.ShouldBe(item.Id.Value);
        response.ProductId.ShouldBe(item.ProductId.Value);
        response.LocationId.ShouldBe(item.LocationId.Value);
        response.Quantity.ShouldBe(0.5m);
        response.MinimumQuantity.ShouldBe(1m);
        response.UnitId.ShouldBe(unitId.Value);
        response.Notes.ShouldBe("low stock");
    }
}