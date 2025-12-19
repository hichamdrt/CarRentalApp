using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRental.Core.Entities;

/// <summary>
/// Classe représentant un véhicule disponible à la location
/// Table "Vehicles" dans la base de données
/// </summary>
public class Vehicle
{
    /// <summary>
    /// Identifiant unique du véhicule (Clé primaire)
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Marque du véhicule (ex: Tesla, BMW, Mercedes)
    /// </summary>
    [Required]
    public string Brand { get; set; } = string.Empty;

    /// <summary>
    /// Modèle du véhicule (ex: Model 3, X5, S-Class)
    /// </summary>
    [Required]
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// Plaque d'immatriculation unique du véhicule
    /// </summary>
    [Required]
    public string LicensePlate { get; set; } = string.Empty;

    /// <summary>
    /// Année de fabrication du véhicule
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Prix de location par jour en euros
    /// [Column(TypeName = "decimal(18,2)")] = précision SQL: 18 chiffres, 2 décimales
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal DailyRate { get; set; }

    /// <summary>
    /// Indique si le véhicule est disponible pour la location
    /// true = disponible, false = en location ou en maintenance
    /// </summary>
    public bool IsAvailable { get; set; } = true;

    /// <summary>
    /// URL de l'image du véhicule (optionnelle)
    /// </summary>
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Clé étrangère (Foreign Key) vers VehicleType
    /// Relie ce véhicule à un type (Sedan, SUV, Luxury)
    /// </summary>
    public int VehicleTypeId { get; set; }

    /// <summary>
    /// Navigation Property: Le type de ce véhicule
    /// Entity Framework charge automatiquement cette propriété
    /// Relation Many-to-One: Plusieurs véhicules -> Un type
    /// </summary>
    public VehicleType? VehicleType { get; set; }

    /// <summary>
    /// Navigation Property: Liste de toutes les réservations pour ce véhicule
    /// Relation One-to-Many: Un véhicule -> Plusieurs réservations
    /// </summary>
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    /// <summary>
    /// Propriété calculée: Nom complet du véhicule (Brand + Model)
    /// Le "=>" indique une propriété en lecture seule calculée automatiquement
    /// Exemple: "Tesla Model 3"
    /// </summary>
    public string FullName => $"{Brand} {Model}";
}
