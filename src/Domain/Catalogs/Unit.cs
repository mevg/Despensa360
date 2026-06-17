namespace Despensa360.Domain.Catalogs;

public class Unit : Entity<UnitId>
{
    public string Name { get; private set; }
    public string Abbreviation { get; set; }
    public bool AllowDecimals { get; private set; }
    public bool IsActive { get; private set; } = true;
    private Unit(UnitId id, string name, string abbreviation, bool allowDecimals) : base(id)
    {
        Name = name;
        Abbreviation = abbreviation;
        AllowDecimals = allowDecimals;
    }

    public static Unit Create(string name, string abbreviation, bool allowDecimals)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new DomainException("Unit name is required.");
        }

        if (string.IsNullOrEmpty(abbreviation))
        {
            throw new DomainException("Unit abbreviation is required.");
        }
        return new Unit(UnitId.Create(), name, abbreviation, allowDecimals);
    }

    public void SetInactive() => IsActive = false;
}