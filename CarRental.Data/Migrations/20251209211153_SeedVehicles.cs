using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarRental.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedVehicles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Vehicles",
                columns: new[] { "Id", "Brand", "DailyRate", "ImageUrl", "IsAvailable", "LicensePlate", "Model", "VehicleTypeId", "Year" },
                values: new object[,]
                {
                    { 1, "Tesla", 120.00m, "https://images.unsplash.com/photo-1536700503339-1e4b06520771?q=80&w=1000&auto=format&fit=crop", true, "TSLA-001", "Model 3", 1, 2024 },
                    { 2, "BMW", 150.00m, "https://images.unsplash.com/photo-1556189250-72ba954522cd?q=80&w=1000&auto=format&fit=crop", true, "BMW-X5-02", "X5", 2, 2023 },
                    { 3, "Mercedes", 250.00m, "https://images.unsplash.com/photo-1618843479313-40f8afb4b4d8?q=80&w=1000&auto=format&fit=crop", true, "BENZ-S-03", "S-Class", 3, 2024 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
