namespace Despensa360.Domain.Catalogs;

public class Location : Entity<LocationId>
{
    public string Name { get; private set; }
    public LocationId? ParentLocationId { get; private set; }
    public bool IsActive { get; private set; } = true;
    private Location(LocationId id, string name, LocationId? parentLocationId) : base(id)
    {
        Name = name;
        ParentLocationId = parentLocationId;
    }

    public static Location Create(string name, LocationId? parentLocationId)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new DomainException("Location name is required.");
        }

        return new Location(
            LocationId.Create(),
            name,
            parentLocationId);
    }

    public void SetInactive() => IsActive = false;
}