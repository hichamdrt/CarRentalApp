using Microsoft.EntityFrameworkCore;
using CarRental.Core.Entities;
using CarRental.Core.Enums;

namespace CarRental.Data;

/// <summary>
/// DbContext principal de l'application CarRental
/// Entity Framework Core utilise cette classe pour gérer la base de données
/// Elle configure les tables, relations et données initiales
/// </summary>
public class CarRentalDbContext : DbContext
{
    /// <summary>
    /// Constructeur du DbContext
    /// Les options (DbContextOptions) contiennent la chaîne de connexion SQL Server
    /// </summary>
    public CarRentalDbContext(DbContextOptions<CarRentalDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// DbSet représentant la table "Users" dans la base de données
    /// Permet d'effectuer des requêtes LINQ sur les utilisateurs
    /// Exemple: context.Users.Where(u => u.Email == "admin@carrental.com")
    /// </summary>
    public DbSet<User> Users { get; set; }
    
    /// <summary>
    /// DbSet représentant la table "Vehicles"
    /// Contient tous les véhicules disponibles à la location
    /// </summary>
    public DbSet<Vehicle> Vehicles { get; set; }
    
    /// <summary>
    /// DbSet représentant la table "VehicleTypes"
    /// Contient les catégories de véhicules (Sedan, SUV, Luxury)
    /// </summary>
    public DbSet<VehicleType> VehicleTypes { get; set; }
    
    /// <summary>
    /// DbSet représentant la table "Bookings"
    /// Contient toutes les réservations des clients
    /// </summary>
    public DbSet<Booking> Bookings { get; set; }
    
    /// <summary>
    /// DbSet représentant la table "Payments"
    /// Contient tous les paiements effectués
    /// </summary>
    public DbSet<Payment> Payments { get; set; }

    /// <summary>
    /// Méthode appelée par Entity Framework pour configurer le modèle de base de données
    /// Utilisée pour:
    /// - Définir les relations entre tables
    /// - Configurer la précision des colonnes
    /// - Ajouter des données initiales (Seed Data)
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ============================================
        // CONFIGURATION DES TYPES DE COLONNES
        // ============================================
        // Les champs de type decimal doivent avoir une précision définie pour SQL Server
        
        // Configuration du prix journalier des véhicules (18 chiffres, 2 décimales)
        modelBuilder.Entity<Vehicle>()
            .Property(v => v.DailyRate)
            .HasPrecision(18, 2);

        // Configuration du prix total des réservations
        modelBuilder.Entity<Booking>()
            .Property(b => b.TotalPrice)
            .HasPrecision(18, 2);

        // Configuration du montant des paiements
        modelBuilder.Entity<Payment>()
            .Property(p => p.Amount)
            .HasPrecision(18, 2);

        // ============================================
        // DONNÉES INITIALES (SEED DATA)
        // ============================================
        // Ces données sont automatiquement insérées lors de la création de la base

        // SEED DATA 1: Types de véhicules (3 catégories)
        modelBuilder.Entity<VehicleType>().HasData(
            new VehicleType { Id = 1, Name = "Sedan", Description = "Standard 4-door sedan" },
            new VehicleType { Id = 2, Name = "SUV", Description = "Sport Utility Vehicle" },
            new VehicleType { Id = 3, Name = "Luxury", Description = "High-end luxury vehicle" }
        );

        // SEED DATA 2: Utilisateur administrateur par défaut
        // Email: admin@carrental.com | Mot de passe: admin123
        // Cet utilisateur peut se connecter au Back-Office (application WPF)
        modelBuilder.Entity<User>().HasData(
            new User 
            { 
                Id = 1, 
                FirstName = "Admin", 
                LastName = "System", 
                Email = "admin@carrental.com", 
                PasswordHash = "admin123", // NOTE: En production, utiliser BCrypt ou Argon2
                Role = UserRole.Admin 
            }
        );

        // SEED DATA 3: 10 véhicules disponibles à la location
        // Chaque véhicule a: marque, modèle, plaque, année, prix/jour, type
        modelBuilder.Entity<Vehicle>().HasData(
            // Véhicule 1: Tesla Model 3 (Sedan) - 120€/jour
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
            },
            
            // ===================================================
            // VÉHICULES NON DISPONIBLES (Actuellement en location)
            // ===================================================
            
            // Véhicule 11: Honda Civic (Sedan) - En location - 55€/jour
            new Vehicle
            {
                Id = 11,
                Brand = "Honda",
                Model = "Civic",
                LicensePlate = "HON-CIV-11",
                Year = 2023,
                DailyRate = 55.00m,
                IsAvailable = false,  // ← En location actuellement
                ImageUrl = "https://images.unsplash.com/photo-1590362891991-f776e747a588?q=80&w=1000&auto=format&fit=crop",
                VehicleTypeId = 1 // Sedan
            },
            
            // Véhicule 12: Audi Q7 (SUV) - En location - 180€/jour
            new Vehicle
            {
                Id = 12,
                Brand = "Audi",
                Model = "Q7",
                LicensePlate = "AUDI-Q7-12",
                Year = 2024,
                DailyRate = 180.00m,
                IsAvailable = false,  // ← En location actuellement
                ImageUrl = "https://images.unsplash.com/photo-1617814076367-b759c7d7e738?q=80&w=1000&auto=format&fit=crop",
                VehicleTypeId = 2 // SUV
            },
            
            // Véhicule 13: Mercedes E-Class (Luxury) - En location - 220€/jour
            new Vehicle
            {
                Id = 13,
                Brand = "Mercedes",
                Model = "E-Class",
                LicensePlate = "BENZ-E-13",
                Year = 2024,
                DailyRate = 220.00m,
                IsAvailable = false,  // ← En location actuellement
                ImageUrl = "https://images.unsplash.com/photo-1618843479313-40f8afb4b4d8?q=80&w=1000&auto=format&fit=crop",
                VehicleTypeId = 3 // Luxury
            },
            
            // Véhicule 14: Nissan Altima (Sedan) - En location - 60€/jour
            new Vehicle
            {
                Id = 14,
                Brand = "Nissan",
                Model = "Altima",
                LicensePlate = "NIS-ALT-14",
                Year = 2023,
                DailyRate = 60.00m,
                IsAvailable = false,  // ← En location actuellement
                ImageUrl = "https://images.unsplash.com/photo-1619767886558-efdc259cde1a?q=80&w=1000&auto=format&fit=crop",
                VehicleTypeId = 1 // Sedan
            },
            
            // Véhicule 15: Jeep Wrangler (SUV) - En location - 165€/jour
            new Vehicle
            {
                Id = 15,
                Brand = "Jeep",
                Model = "Wrangler",
                LicensePlate = "JEEP-WR-15",
                Year = 2024,
                DailyRate = 165.00m,
                IsAvailable = false,  // ← En location actuellement
                ImageUrl = "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?q=80&w=1000&auto=format&fit=crop",
                VehicleTypeId = 2 // SUV
            }
        );
    }
}
