namespace Despensa360.Infrastructure.Persistence.Configurations;

public class InventoryItemConfiguration : IEntityTypeConfiguration<InventoryItem>
{
    public void Configure(EntityTypeBuilder<InventoryItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("inventory_items");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasConversion<InventoryIdConverter>()
            .HasColumnName("id")
            .IsRequired();

        builder.Property(e => e.ProductId)
            .HasConversion<ProductIdConverter>()
            .HasColumnName("product_id")
            .IsRequired();

        builder.Property(e => e.LocationId)
            .HasConversion<LocationIdConverter>()
            .HasColumnName("location_id")
            .IsRequired();

        builder.ComplexProperty(e => e.Quantity, quantityBuilder =>
            {
                quantityBuilder.Property(q => q.Value)
                    .HasColumnName("quantity")
                    .HasColumnType("numeric(18,2)")
                    .IsRequired();

                quantityBuilder.Property(q => q.UnitId)
                    .HasColumnName("quantity_unit_id")
                    .HasConversion<UnitIdConverter>()
                    .IsRequired();
            }
        );

        // 2. Corregido: Agregado el paréntesis faltante a numeric(18,2)
        builder.ComplexProperty(e => e.MinimumQuantity, quantityBuilder =>
            {
                quantityBuilder.Property(q => q.Value)
                    .HasColumnName("minimum_quantity")
                    .HasColumnType("numeric(18,2)")
                    .IsRequired();

                quantityBuilder.Property(q => q.UnitId)
                    .HasColumnName("minimum_quantity_unit_id")
                    .HasConversion<UnitIdConverter>()
                    .IsRequired();
            }
        );

        builder.Property(e => e.ExpirationDate)
            .HasColumnName("expiration_date")
            .HasColumnType("date");

        builder.Property(e => e.Notes)
            .HasMaxLength(500)
            .HasColumnName("notes");

        builder.HasMany(i => i.Movements)
            .WithOne()
            .HasForeignKey(m => m.InventoryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}