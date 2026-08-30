namespace Despensa360.Domain.Tests;

public class CategoryTests
{
    [Fact]
    public void Category_With_Empty_Name_Should_Thrown_Domain_Exception()
    {
        Should.Throw<DomainException>(() => Category.Create(
            string.Empty,
            null
            )).Message.ShouldBe("Category name is required.");
    }

    [Fact]
    public void Category_Should_Create_An_Id()
    {
        var category = Category.Create("CategoryName", null);
        category.Name.ShouldBe("CategoryName");
        category.IsActive.ShouldBe(true);
        category.Id.ShouldBeOfType<CategoryId>();
    }

    [Fact]
    public void Category_Should_Set_Inactive()
    {
        var category = Category.Create("CategoryName", null);
        category.IsActive.ShouldBe(true);
        category.SetInactive();
        category.IsActive.ShouldBe(false);
    }
}