using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Despensa360.Infrastructure.Migrations;

/// <inheritdoc />
public partial class InitialMigrations : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        ArgumentNullException.ThrowIfNull(migrationBuilder);
        migrationBuilder.CreateTable(
            name: "inventory_items",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                product_id = table.Column<Guid>(type: "uuid", nullable: false),
                location_id = table.Column<Guid>(type: "uuid", nullable: false),
                expiration_date = table.Column<DateOnly>(type: "date", nullable: true),
                notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                minimum_quantity_unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                minimum_quantity = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                quantity_unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                quantity = table.Column<decimal>(type: "numeric(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_inventory_items", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "inventory_movements",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                inventory_id = table.Column<Guid>(type: "uuid", nullable: false),
                type = table.Column<string>(type: "text", nullable: false),
                reason = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                quantity_unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                quantity = table.Column<decimal>(type: "numeric(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_inventory_movements", x => x.id);
                table.ForeignKey(
                    name: "FK_inventory_movements_inventory_items_inventory_id",
                    column: x => x.inventory_id,
                    principalTable: "inventory_items",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_inventory_movements_inventory_id",
            table: "inventory_movements",
            column: "inventory_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        ArgumentNullException.ThrowIfNull(migrationBuilder);
        migrationBuilder.DropTable(
            name: "inventory_movements");

        migrationBuilder.DropTable(
            name: "inventory_items");
    }
}