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

    internal Quantity Add(Quantity quantity)
    {
        EnsureSameUnit(quantity);

        return Create(Value + quantity.Value, UnitId);
    }

    internal Quantity Subtract(Quantity quantity)
    {
        EnsureSameUnit(quantity);

        if (quantity.Value > Value)
        {
            throw new DomainException("Quantity cannot be negative.");
        }

        return Create(Value - quantity.Value, UnitId);
    }

    private void EnsureSameUnit(Quantity quantity)
    {
        if (UnitId != quantity.UnitId)
        {
            throw new DomainException("Quantity unit does not match.");
        }
    }
}