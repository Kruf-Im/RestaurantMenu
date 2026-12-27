using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantMenu.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261227155617_RequireDishCategoryAndUniqueIngredients : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Ingredients_NormalizedName",
            table: "Ingredients");

        migrationBuilder.AlterColumn<int>(
            name: "CategoryId",
            table: "Dishes",
            type: "integer",
            nullable: false,
            defaultValue: 0,
            oldClrType: typeof(int),
            oldType: "integer",
            oldNullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Ingredients_NormalizedName",
            table: "Ingredients",
            column: "NormalizedName",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Ingredients_NormalizedName",
            table: "Ingredients");

        migrationBuilder.AlterColumn<int>(
            name: "CategoryId",
            table: "Dishes",
            type: "integer",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "integer");

        migrationBuilder.CreateIndex(
            name: "IX_Ingredients_NormalizedName",
            table: "Ingredients",
            column: "NormalizedName");
    }
}
