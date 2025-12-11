using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarRental.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreVehicles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Vehicles",
                columns: new[] { "Id", "Brand", "DailyRate", "ImageUrl", "IsAvailable", "LicensePlate", "Model", "VehicleTypeId", "Year" },
                values: new object[,]
                {
                    { 4, "Audi", 110.00m, "https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?q=80&w=1000&auto=format&fit=crop", true, "AUDI-A4-04", "A4", 1, 2024 },
                    { 5, "Porsche", 280.00m, "https://images.unsplash.com/photo-1503376780353-7e6692767b70?q=80&w=1000&auto=format&fit=crop", true, "POR-CAY-05", "Cayenne", 3, 2024 },
                    { 6, "Range Rover", 200.00m, "https://images.unsplash.com/photo-1606016159991-dfe4f2746ad5?q=80&w=1000&auto=format&fit=crop", true, "RR-SPT-06", "Sport", 2, 2023 },
                    { 7, "Toyota", 75.00m, "https://images.unsplash.com/photo-1621007947382-bb3c3994e3fb?q=80&w=1000&auto=format&fit=crop", true, "TOY-CAM-07", "Camry", 1, 2024 },
                    { 8, "Ford", 180.00m, "https://images.unsplash.com/photo-1584345604476-8ec5e12e42dd?q=80&w=1000&auto=format&fit=crop", true, "FRD-MST-08", "Mustang", 3, 2024 },
                    { 9, "Volkswagen", 65.00m, "https://images.unsplash.com/photo-1471444928139-48c5bf5173f8?q=80&w=1000&auto=format&fit=crop", true, "VW-GLF-09", "Golf", 1, 2023 },
                    { 10, "Lexus", 160.00m, "https://images.unsplash.com/photo-1549399542-7e3f8b79c341?q=80&w=1000&auto=format&fit=crop", true, "LEX-ES-10", "ES 350", 3, 2024 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
