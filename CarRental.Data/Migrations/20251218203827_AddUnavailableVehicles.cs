using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarRental.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUnavailableVehicles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Vehicles",
                columns: new[] { "Id", "Brand", "DailyRate", "ImageUrl", "IsAvailable", "LicensePlate", "Model", "VehicleTypeId", "Year" },
                values: new object[,]
                {
                    { 11, "Honda", 55.00m, "https://images.unsplash.com/photo-1590362891991-f776e747a588?q=80&w=1000&auto=format&fit=crop", false, "HON-CIV-11", "Civic", 1, 2023 },
                    { 12, "Audi", 180.00m, "https://images.unsplash.com/photo-1617814076367-b759c7d7e738?q=80&w=1000&auto=format&fit=crop", false, "AUDI-Q7-12", "Q7", 2, 2024 },
                    { 13, "Mercedes", 220.00m, "https://images.unsplash.com/photo-1618843479313-40f8afb4b4d8?q=80&w=1000&auto=format&fit=crop", false, "BENZ-E-13", "E-Class", 3, 2024 },
                    { 14, "Nissan", 60.00m, "https://images.unsplash.com/photo-1619767886558-efdc259cde1a?q=80&w=1000&auto=format&fit=crop", false, "NIS-ALT-14", "Altima", 1, 2023 },
                    { 15, "Jeep", 165.00m, "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?q=80&w=1000&auto=format&fit=crop", false, "JEEP-WR-15", "Wrangler", 2, 2024 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 15);
        }
    }
}
