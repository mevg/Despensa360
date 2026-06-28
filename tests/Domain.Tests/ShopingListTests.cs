namespace Despensa360.Domain.Tests;

public class ShopingListTests
{
    [Fact]
    public void Create_Should_Set_Initial_State()
    {
        var name = "Costco";
        var shoppingList = ShoppingList.Create(name);
        shoppingList.Name.ShouldBe("Costco");
        shoppingList.Status.ShouldBe(ShoppingListStatus.Draft);
        shoppingList.Items.ShouldBeEmpty();
    }

    [Fact]
    public void Create_Should_Throw_When_Name_Is_Empty()
    {
        Should.Throw<DomainException>(() =>
        {
            _ = ShoppingList.Create("");
        }).Message.ShouldBe("Name is required.");
    }

    [Fact]
    public void AddItem_Should_Add_Item()
    {
        var productId = new ProductId(Guid.Parse("c11eaa40-0437-4e0b-bd02-cf7731c2fc25"));
        var unit = Unit.Create("bag", "bag", false);
        var quantity = Quantity.Create(1, unit.Id);
        var shoppingList = ShoppingList.Create("Costco");

        shoppingList.AddItem(productId, quantity, "need more");

        _ = shoppingList.Items.ShouldHaveSingleItem();
    }

    [Fact]
    public void AddItem_Should_Increase_Quantity_When_Product_And_Unit_Already_Exist()
    {
        var productId = new ProductId(Guid.Parse("c11eaa40-0437-4e0b-bd02-cf7731c2fc25"));
        var unit = Unit.Create("bag", "bag", false);
        var quantity = Quantity.Create(1, unit.Id);
        var shoppingList = ShoppingList.Create("Costco");

        shoppingList.AddItem(productId, quantity, "need more");
        shoppingList.AddItem(productId, Quantity.Create(2, unit.Id), "more mroe");
        _ = shoppingList.Items.ShouldHaveSingleItem();
        var item = shoppingList.Items.First();
        item.Quantity.Value.ShouldBe(3);
        item.ProductId.ShouldBe(productId);
        item.Quantity.UnitId.ShouldBe(unit.Id);
    }

    [Fact]
    public void RemoveItem_Should_Remove_Item()
    {
        var productId = new ProductId(Guid.Parse("c11eaa40-0437-4e0b-bd02-cf7731c2fc25"));
        var unit = Unit.Create("bag", "bag", false);
        var quantity = Quantity.Create(1, unit.Id);
        var shoppingList = ShoppingList.Create("Costco");

        shoppingList.AddItem(productId, quantity, "need more");

        _ = shoppingList.Items.ShouldHaveSingleItem();
        var item = shoppingList.Items.First();
        shoppingList.RemoveItem(item.Id);
        shoppingList.Items.ShouldBeEmpty();
    }

    [Fact]
    public void CheckItem_Should_Check_Item()
    {
        var productId = new ProductId(Guid.Parse("c11eaa40-0437-4e0b-bd02-cf7731c2fc25"));
        var unit = Unit.Create("bag", "bag", false);
        var quantity = Quantity.Create(1, unit.Id);
        var shoppingList = ShoppingList.Create("Costco");

        shoppingList.AddItem(productId, quantity, "need more");

        var item = shoppingList.Items.First();
        shoppingList.CheckItem(item.Id);

        item.IsChecked.ShouldBeTrue();
    }

    [Fact]
    public void UncheckItem_Should_Uncheck_Item()
    {
        var productId = new ProductId(Guid.Parse("c11eaa40-0437-4e0b-bd02-cf7731c2fc25"));
        var unit = Unit.Create("bag", "bag", false);
        var quantity = Quantity.Create(1, unit.Id);
        var shoppingList = ShoppingList.Create("Costco");

        shoppingList.AddItem(productId, quantity, "need more");

        var item = shoppingList.Items.First();
        shoppingList.CheckItem(item.Id);

        item.IsChecked.ShouldBeTrue();

        shoppingList.UncheckItem(item.Id);
        item.IsChecked.ShouldBeFalse();
    }

    [Fact]
    public void Complete_Should_Throw_When_List_Is_Empty()
    {
        // var productId = new ProductId(Guid.Parse("c11eaa40-0437-4e0b-bd02-cf7731c2fc25"));
        // var unit = Unit.Create("bag", "bag", false);
        // var quantity = Quantity.Create(1, unit.Id);
        var shoppingList = ShoppingList.Create("Costco");

        Should.Throw<DomainException>(() =>
        {
            shoppingList.Complete();
        }).Message.ShouldBe("Cannot complete an empty shopping list.");


    }

    [Fact]
    public void Complete_Should_Throw_When_Has_Unchecked_Items()
    {
        var productId = new ProductId(Guid.Parse("c11eaa40-0437-4e0b-bd02-cf7731c2fc25"));
        var unit = Unit.Create("bag", "bag", false);
        var quantity = Quantity.Create(1, unit.Id);
        var shoppingList = ShoppingList.Create("Costco");

        shoppingList.AddItem(productId, quantity, "need more");

        Should.Throw<DomainException>(() =>
        {
            shoppingList.Complete();
        }).Message.ShouldBe("Cannot complete with unchecked items.");
    }

    [Fact]
    public void Complete_Should_Set_Status_To_Completed()
    {
        var productId = new ProductId(Guid.Parse("c11eaa40-0437-4e0b-bd02-cf7731c2fc25"));
        var unit = Unit.Create("bag", "bag", false);
        var quantity = Quantity.Create(1, unit.Id);
        var shoppingList = ShoppingList.Create("Costco");

        shoppingList.AddItem(productId, quantity, "need more");

        var item = shoppingList.Items.First();
        shoppingList.CheckItem(item.Id);

        shoppingList.Complete();

        shoppingList.Status.ShouldBe(ShoppingListStatus.Completed);
    }

    [Fact]
    public void Cancel_Should_Set_Status_To_Cancelled()
    {
        var shoppingList = ShoppingList.Create("Costco");
        shoppingList.Cancel();

        shoppingList.Status.ShouldBe(ShoppingListStatus.Cancelled);
    }

    [Fact]
    public void AddItem_Should_Throw_When_List_Is_Completed()
    {
        var productId = new ProductId(Guid.Parse("c11eaa40-0437-4e0b-bd02-cf7731c2fc25"));
        var unit = Unit.Create("bag", "bag", false);
        var quantity = Quantity.Create(1, unit.Id);
        var shoppingList = ShoppingList.Create("Costco");

        shoppingList.AddItem(productId, quantity, "need more");

        var item = shoppingList.Items.First();
        shoppingList.CheckItem(item.Id);

        shoppingList.Complete();

        Should.Throw<DomainException>(() =>
        {
            shoppingList.AddItem(productId, Quantity.Create(1, unit.Id), "test");
        }).Message.ShouldBe("Cannot modify a completed or cancelled shopping list.");
    }

    [Fact]
    public void AddItem_Should_Throw_When_List_Is_Cancelled()
    {
        var productId = new ProductId(Guid.Parse("c11eaa40-0437-4e0b-bd02-cf7731c2fc25"));
        var unit = Unit.Create("bag", "bag", false);
        var quantity = Quantity.Create(1, unit.Id);
        var shoppingList = ShoppingList.Create("Costco");

        shoppingList.Cancel();

        Should.Throw<DomainException>(() =>
        {
            shoppingList.AddItem(productId, quantity, "need more");
        }).Message.ShouldBe("Cannot modify a completed or cancelled shopping list.");
    }
}