namespace Despensa360.Infrastructure.Tests;

public class InventoryRepositoryTests : IAsyncLifetime, IDisposable
{
    private readonly PostgreSqlContainer _postgresContainer = new PostgreSqlBuilder("postgres:16-alpine")
        .WithDatabase("despensa360_tests")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    private ApplicationDbContext _context = null!;
    private InventoryRepository _repository = null!;
    private bool _disposed; // Bandera de control para evitar doble eliminación

    [Fact]
    public async Task Add_Should_Persist_InventoryItem_With_ComplexTypes_And_StronglyTypedIds()
    {
        var productId = new ProductId(Guid.NewGuid());
        var locationId = new LocationId(Guid.NewGuid());
        var unitId = new UnitId(Guid.NewGuid());

        var quantity = Quantity.Create(10.5m, unitId);
        var minQuantity = Quantity.Create(1.1m, unitId);

        var inventoryItem = InventoryItem.Create(
            productId,
            locationId,
            quantity,
            minQuantity,
            DateOnly.FromDateTime(DateTime.Now.AddDays(6)),
            "this is a note.");

        await _repository.AddAsync(inventoryItem);
        _ = await _context.SaveChangesAsync();

        _context.ChangeTracker.Clear();

        var persistedItem = await _repository.GetByIdAsync(inventoryItem.Id);
        _ = persistedItem.ShouldNotBeNull();
        persistedItem.Id.ShouldBe(inventoryItem.Id);
        persistedItem.ProductId.ShouldBe(productId);
        persistedItem.LocationId.ShouldBe(locationId);
        persistedItem.Quantity.ShouldBe(quantity);
        persistedItem.Quantity.UnitId.ShouldBe(unitId);
        persistedItem.MinimumQuantity.ShouldBe(minQuantity);
        persistedItem.MinimumQuantity.UnitId.ShouldBe(unitId);

        persistedItem.Notes.ShouldBe(inventoryItem.Notes);
    }

    public async Task InitializeAsync()
    {
        await _postgresContainer.StartAsync();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(_postgresContainer.GetConnectionString())
            .Options;

        _context = new ApplicationDbContext(options);
        _ = await _context.Database.EnsureCreatedAsync();
        _repository = new InventoryRepository(_context);
    }

    // Método de IAsyncLifetime usado por xUnit
    public async Task DisposeAsync()
    {
        if (_context is not null)
        {
            await _context.DisposeAsync();
        }

        if (_postgresContainer is not null)
        {
            await _postgresContainer.DisposeAsync();
        }
    }

    // Implementación correcta y formal de IDisposable
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this); // Indispensable para satisfacer a CA1816
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
        {
            return;
        }

        if (disposing)
        {
            // Liberar recursos manejados
            _context?.Dispose();
        }

        _disposed = true;
    }
}