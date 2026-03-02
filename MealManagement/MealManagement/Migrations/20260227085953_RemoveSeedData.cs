using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MealManagement.Migrations
{
    /// <inheritdoc />
    public partial class RemoveSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MealTypes",
                keyColumn: "MealTypeId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MealTypes",
                keyColumn: "MealTypeId",
                keyValue: 2);

            migrationBuilder.CreateIndex(
                name: "IX_MealRecords_EmployeeId_MealTypeId_MealDate",
                table: "MealRecords",
                columns: new[] { "EmployeeId", "MealTypeId", "MealDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MealRecords_MealTypeId",
                table: "MealRecords",
                column: "MealTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_MealRecords_Employees_EmployeeId",
                table: "MealRecords",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MealRecords_MealTypes_MealTypeId",
                table: "MealRecords",
                column: "MealTypeId",
                principalTable: "MealTypes",
                principalColumn: "MealTypeId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MealRecords_Employees_EmployeeId",
                table: "MealRecords");

            migrationBuilder.DropForeignKey(
                name: "FK_MealRecords_MealTypes_MealTypeId",
                table: "MealRecords");

            migrationBuilder.DropIndex(
                name: "IX_MealRecords_EmployeeId_MealTypeId_MealDate",
                table: "MealRecords");

            migrationBuilder.DropIndex(
                name: "IX_MealRecords_MealTypeId",
                table: "MealRecords");

            migrationBuilder.InsertData(
                table: "MealTypes",
                columns: new[] { "MealTypeId", "FixedPrice", "MealName" },
                values: new object[,]
                {
                    { 1, 50m, "Breakfast" },
                    { 2, 80m, "Lunch" }
                });
        }
    }
}
