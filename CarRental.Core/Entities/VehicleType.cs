using System.ComponentModel.DataAnnotations;

namespace CarRental.Core.Entities;

/// <summary>
/// Classe représentant un type/catégorie de véhicule
/// Exemples: Sedan, SUV, Luxury
/// Table "VehicleTypes" dans la base de données
/// </summary>
public class VehicleType
{
    /// <summary>
    /// Identifiant unique du type de véhicule (Clé primaire)
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nom du type de véhicule
    /// Exemples: "Sedan", "SUV", "Luxury"
    /// </summary>
    [Required]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Description du type de véhicule (optionnelle)
    /// Exemple: "Standard 4-door sedan"
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Navigation Property: Liste des véhicules de ce type
    /// Relation One-to-Many: Un type -> Plusieurs véhicules
    /// Exemple: Le type "SUV" contient [BMW X5, Range Rover Sport, ...]
    /// </summary>
    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
