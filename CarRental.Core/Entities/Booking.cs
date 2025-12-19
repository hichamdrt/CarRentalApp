using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using CarRental.Core.Enums;

namespace CarRental.Core.Entities;

/// <summary>
/// Classe représentant une réservation de véhicule
/// C'est l'entité centrale qui relie un User à un Vehicle
/// Table "Bookings" dans la base de données
/// </summary>
public class Booking
{
    /// <summary>
    /// Identifiant unique de la réservation (Clé primaire)
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Clé étrangère (Foreign Key) vers User
    /// ID du client qui fait la réservation
    /// </summary>
    public int UserId { get; set; }
    
    /// <summary>
    /// Navigation Property: L'utilisateur qui a fait cette réservation
    /// Entity Framework charge automatiquement cette propriété avec Include()
    /// </summary>
    public User? User { get; set; }

    /// <summary>
    /// Clé étrangère (Foreign Key) vers Vehicle
    /// ID du véhicule réservé
    /// </summary>
    public int VehicleId { get; set; }
    
    /// <summary>
    /// Navigation Property: Le véhicule réservé
    /// Permet d'accéder aux infos du véhicule (marque, modèle, prix, etc.)
    /// </summary>
    public Vehicle? Vehicle { get; set; }

    /// <summary>
    /// Date de début de la location
    /// </summary>
    public DateTime StartDate { get; set; }
    
    /// <summary>
    /// Date de fin de la location
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// Prix total de la réservation (calculé = nombre de jours × prix/jour)
    /// Type decimal pour la précision monétaire
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalPrice { get; set; }

    /// <summary>
    /// Statut de la réservation:
    /// - Pending (0) = En attente de paiement
    /// - Confirmed (1) = Payée et confirmée
    /// - Cancelled (2) = Annulée
    /// - Completed (3) = Terminée
    /// Valeur par défaut: Pending
    /// </summary>
    public BookingStatus Status { get; set; } = BookingStatus.Pending;

    /// <summary>
    /// Date et heure de création de la réservation
    /// DateTime.UtcNow = date/heure actuelle en UTC (temps universel)
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
