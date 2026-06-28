namespace Despensa360.Domain.SharedKernel;

public record struct Quantity(decimal Value, UnitId UnitId)
{
    public static Quantity Create(decimal value, UnitId unitId)
    {
        if (value < 0)
        {
            throw new DomainException("Quantity cannot be negative.");
        }

        return new Quantity(value, unitId);
    }

    public readonly Quantity Add(Quantity quantity)
    {
        EnsureSameUnit(quantity);

        return Create(Value + quantity.Value, UnitId);
    }

    public readonly Quantity Subtract(Quantity quantity)
    {
        EnsureSameUnit(quantity);

        if (quantity.Value > Value)
        {
            throw new DomainException("Quantity cannot be negative.");
        }

        return Create(Value - quantity.Value, UnitId);
    }

    private readonly void EnsureSameUnit(Quantity quantity)
    {
        if (UnitId != quantity.UnitId)
        {
            throw new DomainException("Quantity unit does not match.");
        }
    }
}