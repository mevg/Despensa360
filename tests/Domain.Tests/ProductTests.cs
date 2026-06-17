using Despensa360.Domain.Common;
using Despensa360.Domain.Products;

namespace Despensa360.Domain.Tests;

public class ProductTests
{
    [Fact]
    public void ProductWithEmptyNameShouldThrowDomainExceptions()
    {
        Should.Throw<DomainException>(() => Product.Create(
            "",
            "",
            CategoryId.Create(),
            UnitId.Create(),
            true,
            10)
        ).Message.ShouldBe("Product name is required.");
    }
}