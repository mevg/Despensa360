namespace Despensa360.Infrastructure.Persistence.Configurations;

public sealed class InventoryMovementConfiguration : IEntityTypeConfiguration<InventoryMovement>
{
    public void Configure(EntityTypeBuilder<InventoryMovement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("inventory_movements");

        builder.HasKey(e => e.Id);
        builder.Property(m => m.Id)
            .HasConversion(
                id => id.Value,
                value => new InventoryMovementId(value))
            .HasColumnName("id")
            .IsRequired();

        builder.Property(m => m.InventoryId)
            .HasConversion<InventoryIdConverter>()
            .HasColumnName("inventory_id")
            .IsRequired();

        builder.Property(m => m.Type)
            .HasColumnName("type")
            .HasConversion<string>()
            .IsRequired();

        builder.Property(m => m.Reason)
            .HasColumnName("reason")
            .HasMaxLength(250)
            .IsRequired();

        builder.Property(m => m.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.ComplexProperty(m => m.Quantity, quantityBuilder =>
        {
            quantityBuilder.Property(q => q.Value)
                .HasColumnName("quantity")
                .HasColumnType("numeric(18,2)")
                .IsRequired();

            quantityBuilder.Property(q => q.UnitId)
                .HasConversion<UnitIdConverter>()
                .HasColumnName("quantity_unit_id")
                .IsRequired();
        });
    }
}