using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MealManagement.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "MealTypes",
                columns: new[] { "MealTypeId", "FixedPrice", "MealName" },
                values: new object[,]
                {
                    { 1, 50m, "Breakfast" },
                    { 2, 80m, "Lunch" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MealTypes",
                keyColumn: "MealTypeId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MealTypes",
                keyColumn: "MealTypeId",
                keyValue: 2);
        }
    }
}
