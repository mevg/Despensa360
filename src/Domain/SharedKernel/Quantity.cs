namespace Despensa360.Domain.SharedKernel;

public sealed record Quantity(decimal Value, UnitId UnitId)
{
    public static Quantity Create(decimal value, UnitId unitId)
    {
        if (value < 0)
        {
            throw new DomainException("Quantity cannot be negative.");
        }

        return new Quantity(value, unitId);
    }
}