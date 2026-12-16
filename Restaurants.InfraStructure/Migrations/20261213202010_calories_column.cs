using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurants.InfraStructure.Migrations;

/// <inheritdoc />
public partial class _20261213202010_calories_column : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "KiloCalories",
            table: "Dishes",
            type: "int",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "KiloCalories",
            table: "Dishes");
    }
}
