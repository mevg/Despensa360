namespace Despensa360.Domain.Tests;

public class InventoryTests
{
    [Fact]
    public void Create_Should_Set_Initial_State()
    {
        var productId = new ProductId(Guid.Parse("c11eaa40-0437-4e0b-bd02-cf7731c2fc25"));
        var locationId = new LocationId(Guid.Parse("d3ab178f-e9dd-4b60-ad83-fc11ce8b50a1"));
        var unit = Unit.Create("kilogramos", "kg", true);
        var quantity = Quantity.Create(1.3m, unit.Id);
        var minimumQuantity = Quantity.Create(0.3m, unit.Id);
        var expirationDate = new DateOnly(2026, 10, 10);
        var notes = "this is a note.";
        var item = InventoryItem.Create(
            productId,
            locationId,
            quantity,
            minimumQuantity,
            expirationDate,
            "this is a note."
        );

        item.ProductId.ShouldBe(productId);
        item.LocationId.ShouldBe(locationId);
        item.Quantity.ShouldBe(quantity);
        item.MinimumQuantity.ShouldBe(minimumQuantity);
        item.ExpirationDate.ShouldBe(expirationDate);
        item.Notes.ShouldBe(notes);
        _ = item.Movements.ShouldHaveSingleItem();

        var movement = item.Movements.Single();

        movement.Type.ShouldBe(MovementType.Adjust);
        movement.Quantity.ShouldBe(quantity);
        movement.Reason.ShouldBe("Initial inventory quantity.");
    }

    [Fact]
    public void AddStock_Should_Increase_Quantity()
    {
        var productId = new ProductId(Guid.Parse("c11eaa40-0437-4e0b-bd02-cf7731c2fc25"));
        var locationId = new LocationId(Guid.Parse("d3ab178f-e9dd-4b60-ad83-fc11ce8b50a1"));
        var unit = Unit.Create("kilogramos", "kg", true);
        var quantity = Quantity.Create(1.3m, unit.Id);
        var minimumQuantity = Quantity.Create(0.3m, unit.Id);
        var expirationDate = new DateOnly(2026, 10, 10);
        var notes = "this is a note.";
        var item = InventoryItem.Create(
            productId,
            locationId,
            quantity,
            minimumQuantity,
            expirationDate,
            notes
        );

        item.AddStock(Quantity.Create(2.0m, unit.Id), "add new stock");

        item.Quantity.Value.ShouldBe(3.3m);
        item.Movements.Count.ShouldBe(2);

        var movement = item.Movements.First(m => m.Type == MovementType.In);
        movement.Type.ShouldBe(MovementType.In);
        movement.Reason.ShouldBe("add new stock");
    }
    [Fact]
    public void Consume_Should_Decrease_Quantity()
    {
        var productId = new ProductId(Guid.Parse("c11eaa40-0437-4e0b-bd02-cf7731c2fc25"));
        var locationId = new LocationId(Guid.Parse("d3ab178f-e9dd-4b60-ad83-fc11ce8b50a1"));
        var unit = Unit.Create("kilogramos", "kg", true);
        var quantity = Quantity.Create(1.3m, unit.Id);
        var minimumQuantity = Quantity.Create(0.3m, unit.Id);
        var expirationDate = new DateOnly(2026, 10, 10);
        var notes = "this is a note.";
        var item = InventoryItem.Create(
            productId,
            locationId,
            quantity,
            minimumQuantity,
            expirationDate,
            notes
        );

        item.Consume(Quantity.Create(1.0m, unit.Id), "remove from stock.");
        item.Quantity.Value.ShouldBe(0.3m);
        item.Movements.Count.ShouldBe(2);

        var movement = item.Movements.First(m => m.Type == MovementType.Out);
        movement.Type.ShouldBe(MovementType.Out);
        movement.Quantity.Value.ShouldBe(1.0m);
        movement.Reason.ShouldBe("remove from stock.");

    }
    [Fact]
    public void Consume_Should_Throw_When_Quantity_Is_Greater_Than_Available()
    {
        var productId = new ProductId(Guid.Parse("c11eaa40-0437-4e0b-bd02-cf7731c2fc25"));
        var locationId = new LocationId(Guid.Parse("d3ab178f-e9dd-4b60-ad83-fc11ce8b50a1"));
        var unit = Unit.Create("kilogramos", "kg", true);
        var quantity = Quantity.Create(1.3m, unit.Id);
        var minimumQuantity = Quantity.Create(0.3m, unit.Id);
        var expirationDate = new DateOnly(2026, 10, 10);
        var notes = "this is a note.";
        var item = InventoryItem.Create(
            productId,
            locationId,
            quantity,
            minimumQuantity,
            expirationDate,
            notes
        );

        Should.Throw<DomainException>(() =>
        {
            item.Consume(Quantity.Create(2.0m, unit.Id), "Error.");
        }).Message.ShouldBe("Insufficient stock.");
    }

    [Fact]
    public void Adjust_Should_Replace_Quantity()
    {
        var productId = new ProductId(Guid.Parse("c11eaa40-0437-4e0b-bd02-cf7731c2fc25"));
        var locationId = new LocationId(Guid.Parse("d3ab178f-e9dd-4b60-ad83-fc11ce8b50a1"));
        var unit = Unit.Create("kilogramos", "kg", true);
        var quantity = Quantity.Create(1.3m, unit.Id);
        var minimumQuantity = Quantity.Create(0.3m, unit.Id);
        var expirationDate = new DateOnly(2026, 10, 10);
        var notes = "this is a note.";
        var item = InventoryItem.Create(
            productId,
            locationId,
            quantity,
            minimumQuantity,
            expirationDate,
            notes
        );

        item.Adjust(Quantity.Create(3.0m, unit.Id), "replace");

        item.Quantity.Value.ShouldBe(3.0m);
        item.Movements.Count.ShouldBe(2);

        // var movement = item.Movements.First(m => m.Type == MovementType.Adjust);
        var movement = item.Movements.Last();
        movement.Type.ShouldBe(MovementType.Adjust);
        movement.Quantity.Value.ShouldBe(3.0m);
        movement.Reason.ShouldBe("replace");
    }

    [Fact]
    public void MoveTo_Should_Change_Location()
    {
        var productId = new ProductId(Guid.Parse("c11eaa40-0437-4e0b-bd02-cf7731c2fc25"));
        var locationId = new LocationId(Guid.Parse("d3ab178f-e9dd-4b60-ad83-fc11ce8b50a1"));
        var unit = Unit.Create("kilogramos", "kg", true);
        var quantity = Quantity.Create(1.3m, unit.Id);
        var minimumQuantity = Quantity.Create(0.3m, unit.Id);
        var expirationDate = new DateOnly(2026, 10, 10);
        var notes = "this is a note.";
        var newLocation = new LocationId(Guid.Parse("50e2caf1-2533-42f1-aa79-0238f41041e9"));
        var item = InventoryItem.Create(
            productId,
            locationId,
            quantity,
            minimumQuantity,
            expirationDate,
            notes
        );

        item.MoveTo(newLocation, "change");
        item.Quantity.Value.ShouldBe(1.3m);
        item.Movements.Count.ShouldBe(2);

        var movement = item.Movements.First(m => m.Type == MovementType.Move);
        movement.Type.ShouldBe(MovementType.Move);
        movement.Quantity.Value.ShouldBe(1.3m);
        movement.Reason.ShouldBe("change");
    }
    [Fact]
    public void IsLowStock_Should_Return_True_When_Quantity_Is_Less_Or_Equal_Minimum()
    {
        var productId = new ProductId(Guid.Parse("c11eaa40-0437-4e0b-bd02-cf7731c2fc25"));
        var locationId = new LocationId(Guid.Parse("d3ab178f-e9dd-4b60-ad83-fc11ce8b50a1"));
        var unit = Unit.Create("kilogramos", "kg", true);
        var quantity = Quantity.Create(0.2m, unit.Id);
        var minimumQuantity = Quantity.Create(0.3m, unit.Id);
        var expirationDate = new DateOnly(2026, 10, 10);
        var notes = "this is a note.";
        var item = InventoryItem.Create(
            productId,
            locationId,
            quantity,
            minimumQuantity,
            expirationDate,
            notes
        );

        var isLowStock = item.IsLowStock();
        isLowStock.ShouldBeTrue();
    }
}