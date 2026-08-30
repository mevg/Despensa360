namespace Despensa360.Application.Tests.Inventory;

[TestSubject(typeof(CreateInventoryItemHandler))]
public class CreateInventoryItemHandlerTest
{
    private readonly IProductRepository _productRepository = Substitute.For<IProductRepository>();
    private readonly ILocationRepository _locationRepository = Substitute.For<ILocationRepository>();
    private readonly IUnitRepository _unitRepository = Substitute.For<IUnitRepository>();
    private readonly IInventoryRepository _inventoryRepository = Substitute.For<IInventoryRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly CreateInventoryItemHandler _handler;

    public CreateInventoryItemHandlerTest()
    {
        _handler = new CreateInventoryItemHandler(
            _inventoryRepository,
            _productRepository,
            _locationRepository,
            _unitRepository,
            _unitOfWork);
    }
    [Fact]
    public async Task Handle_Should_Create_Inventory_Item()
    {
        var productId = "c11eaa40-0437-4e0b-bd02-cf7731c2fc25";
        var locationId = "d3ab178f-e9dd-4b60-ad83-fc11ce8b50a1";
        var unitId = "2aa8745e-ecfc-47ad-8317-cab275fb4b1c";
        var quantity = 3;
        var minimumQuantity = 1;
        var expirationDate = new DateOnly(2026, 7, 1);
        var notes = "this is a note.";

        var command = new CreateInventoryItemCommand(
            productId,
            locationId,
            quantity,
            unitId,
            minimumQuantity,
            expirationDate,
            notes);

        _ = _productRepository
            .ExistsAsync(new ProductId(Guid.Parse(productId)),
                Arg.Any<CancellationToken>())
            .Returns(true);

        _ = _locationRepository
             .ExistsAsync(new LocationId(Guid.Parse(locationId)), Arg.Any<CancellationToken>())
             .Returns(true);

        _ = _unitRepository
             .ExistsAsync(new UnitId(Guid.Parse(unitId)), Arg.Any<CancellationToken>())
             .Returns(true);

        var result = await _handler.Handle(
            command,
            CancellationToken.None);

        await _inventoryRepository
            .Received(1)
            .AddAsync(
                Arg.Is<InventoryItem>(item =>
                    item.ProductId == new ProductId(Guid.Parse(productId)) &&
                    item.LocationId == new LocationId(Guid.Parse(locationId)) &&
                    item.Quantity.Value == 3 &&
                    item.Quantity.UnitId == new UnitId(Guid.Parse(unitId)) &&
                    item.MinimumQuantity.Value == 1 &&
                    item.ExpirationDate == new DateOnly(2026, 7, 1) &&
                    item.Notes == "this is a note."),
                Arg.Any<CancellationToken>());
        _ = await _unitOfWork
            .Received(1)
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Should_Throw_When_Product_Does_Not_Exist()
    {
        var productId = Guid.NewGuid();
        var locationId = Guid.NewGuid();
        var unitId = Guid.NewGuid();

        var command = new CreateInventoryItemCommand(
            productId.ToString(),
            locationId.ToString(),
            1m,
            unitId.ToString(),
            0.5m,
            null,
            null);

        _ = _productRepository
            .ExistsAsync(Arg.Any<ProductId>(), Arg.Any<CancellationToken>())
            .Returns(false);

        var action = () => _handler.Handle(command, CancellationToken.None);

        _ = await action.ShouldThrowAsync<NotFoundException>();

        await _inventoryRepository
            .DidNotReceive()
            .AddAsync(Arg.Any<InventoryItem>(), Arg.Any<CancellationToken>());

        _ = await _unitOfWork
            .DidNotReceive()
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Should_Throw_When_Location_Does_Not_Exist()
    {
        var productId = Guid.NewGuid();
        var locationId = Guid.NewGuid();
        var unitId = Guid.NewGuid();

        var command = new CreateInventoryItemCommand(
            productId.ToString(),
            locationId.ToString(),
            1m,
            unitId.ToString(),
            0.5m,
            null,
            null);


        _ = _locationRepository
            .ExistsAsync(Arg.Any<LocationId>(), Arg.Any<CancellationToken>())
            .Returns(false);

        var action = () => _handler.Handle(command, CancellationToken.None);

        _ = await action.ShouldThrowAsync<NotFoundException>();

        await _inventoryRepository
            .DidNotReceive()
            .AddAsync(Arg.Any<InventoryItem>(), Arg.Any<CancellationToken>());

        _ = await _unitOfWork
            .DidNotReceive()
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Should_Throw_When_Unit_Does_Not_Exist()
    {
        var productId = Guid.NewGuid();
        var locationId = Guid.NewGuid();
        var unitId = Guid.NewGuid();

        var command = new CreateInventoryItemCommand(
            productId.ToString(),
            locationId.ToString(),
            1m,
            unitId.ToString(),
            0.5m,
            null,
            null);


        _ = _unitRepository
            .ExistsAsync(Arg.Any<UnitId>(), Arg.Any<CancellationToken>())
            .Returns(false);

        var action = () => _handler.Handle(command, CancellationToken.None);

        _ = await action.ShouldThrowAsync<NotFoundException>();

        await _inventoryRepository
            .DidNotReceive()
            .AddAsync(Arg.Any<InventoryItem>(), Arg.Any<CancellationToken>());

        _ = await _unitOfWork
            .DidNotReceive()
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}