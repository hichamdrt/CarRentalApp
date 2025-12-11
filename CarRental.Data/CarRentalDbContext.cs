using Microsoft.EntityFrameworkCore;
using CarRental.Core.Entities;
using CarRental.Core.Enums;

namespace CarRental.Data;

public class CarRentalDbContext : DbContext
{
    public CarRentalDbContext(DbContextOptions<CarRentalDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Vehicle> Vehicles { get; set; }
    public DbSet<VehicleType> VehicleTypes { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Payment> Payments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure relationships if needed, though conventions handle most.
        
        // Example: Precision for decimal fields (Price)
        modelBuilder.Entity<Vehicle>()
            .Property(v => v.DailyRate)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Booking>()
            .Property(b => b.TotalPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Payment>()
            .Property(p => p.Amount)
            .HasPrecision(18, 2);

        // Seeding Data (Initial Admin) if desired, or can be done in a separate seeder.
        modelBuilder.Entity<VehicleType>().HasData(
            new VehicleType { Id = 1, Name = "Sedan", Description = "Standard 4-door sedan" },
            new VehicleType { Id = 2, Name = "SUV", Description = "Sport Utility Vehicle" },
            new VehicleType { Id = 3, Name = "Luxury", Description = "High-end luxury vehicle" }
        );

        modelBuilder.Entity<User>().HasData(
            new User 
            { 
                Id = 1, 
                FirstName = "Admin", 
                LastName = "System", 
                Email = "admin@carrental.com", 
                PasswordHash = "admin123", // In production, use BCrypt/Argon2
                Role = UserRole.Admin 
            }
        );

        modelBuilder.Entity<Vehicle>().HasData(
            new Vehicle
            {
                Id = 1,
                Brand = "Tesla",
                Model = "Model 3",
                LicensePlate = "TSLA-001",
                Year = 2024,
                DailyRate = 120.00m,
                IsAvailable = true,
                ImageUrl = "https://images.unsplash.com/photo-1536700503339-1e4b06520771?q=80&w=1000&auto=format&fit=crop",
                VehicleTypeId = 1 // Sedan
            },
            new Vehicle
            {
                Id = 2,
                Brand = "BMW",
                Model = "X5",
                LicensePlate = "BMW-X5-02",
                Year = 2023,
                DailyRate = 150.00m,
                IsAvailable = true,
                ImageUrl = "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?auto=format&fit=crop&q=80&w=1000",
                VehicleTypeId = 2 // SUV
            },
            new Vehicle
            {
                Id = 3,
                Brand = "Mercedes",
                Model = "S-Class",
                LicensePlate = "BENZ-S-03",
                Year = 2024,
                DailyRate = 250.00m,
                IsAvailable = true,
                ImageUrl = "https://images.unsplash.com/photo-1618843479313-40f8afb4b4d8?q=80&w=1000&auto=format&fit=crop",
                VehicleTypeId = 3 // Luxury
            },
            new Vehicle
            {
                Id = 4,
                Brand = "Audi",
                Model = "A4",
                LicensePlate = "AUDI-A4-04",
                Year = 2024,
                DailyRate = 110.00m,
                IsAvailable = true,
                ImageUrl = "https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?q=80&w=1000&auto=format&fit=crop",
                VehicleTypeId = 1 // Sedan
            },
            new Vehicle
            {
                Id = 5,
                Brand = "Porsche",
                Model = "Cayenne",
                LicensePlate = "POR-CAY-05",
                Year = 2024,
                DailyRate = 280.00m,
                IsAvailable = true,
                ImageUrl = "https://images.unsplash.com/photo-1503376780353-7e6692767b70?q=80&w=1000&auto=format&fit=crop",
                VehicleTypeId = 3 // Luxury
            },
            new Vehicle
            {
                Id = 6,
                Brand = "Range Rover",
                Model = "Sport",
                LicensePlate = "RR-SPT-06",
                Year = 2023,
                DailyRate = 200.00m,
                IsAvailable = true,
                ImageUrl = "https://images.unsplash.com/photo-1606016159991-dfe4f2746ad5?q=80&w=1000&auto=format&fit=crop",
                VehicleTypeId = 2 // SUV
            },
            new Vehicle
            {
                Id = 7,
                Brand = "Toyota",
                Model = "Camry",
                LicensePlate = "TOY-CAM-07",
                Year = 2024,
                DailyRate = 75.00m,
                IsAvailable = true,
                ImageUrl = "https://images.unsplash.com/photo-1621007947382-bb3c3994e3fb?q=80&w=1000&auto=format&fit=crop",
                VehicleTypeId = 1 // Sedan
            },
            new Vehicle
            {
                Id = 8,
                Brand = "Ford",
                Model = "Mustang",
                LicensePlate = "FRD-MST-08",
                Year = 2024,
                DailyRate = 180.00m,
                IsAvailable = true,
                ImageUrl = "https://images.unsplash.com/photo-1584345604476-8ec5e12e42dd?q=80&w=1000&auto=format&fit=crop",
                VehicleTypeId = 3 // Luxury
            },
            new Vehicle
            {
                Id = 9,
                Brand = "Volkswagen",
                Model = "Golf",
                LicensePlate = "VW-GLF-09",
                Year = 2023,
                DailyRate = 65.00m,
                IsAvailable = true,
                ImageUrl = "https://images.unsplash.com/photo-1471444928139-48c5bf5173f8?q=80&w=1000&auto=format&fit=crop",
                VehicleTypeId = 1 // Sedan
            },
            new Vehicle
            {
                Id = 10,
                Brand = "Lexus",
                Model = "ES 350",
                LicensePlate = "LEX-ES-10",
                Year = 2024,
                DailyRate = 160.00m,
                IsAvailable = true,
                ImageUrl = "https://images.unsplash.com/photo-1549399542-7e3f8b79c341?q=80&w=1000&auto=format&fit=crop",
                VehicleTypeId = 3 // Luxury
            }
        );
    }
}
