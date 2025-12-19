using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRental.Core.Entities;

/// <summary>
/// Classe représentant un paiement pour une réservation
/// Table "Payments" dans la base de données
/// </summary>
public class Payment
{
    /// <summary>
    /// Identifiant unique du paiement (Clé primaire)
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Clé étrangère (Foreign Key) vers Booking
    /// ID de la réservation associée à ce paiement
    /// </summary>
    public int BookingId { get; set; }
    
    /// <summary>
    /// Navigation Property: La réservation associée à ce paiement
    /// Relation: Une réservation peut avoir un ou plusieurs paiements
    /// </summary>
    public Booking? Booking { get; set; }

    /// <summary>
    /// Montant du paiement en euros
    /// Type decimal pour la précision monétaire (18 chiffres, 2 décimales)
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    /// <summary>
    /// Date et heure du paiement
    /// Valeur par défaut: DateTime.UtcNow (moment actuel)
    /// </summary>
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Méthode de paiement utilisée
    /// Exemples: "CreditCard", "PayPal", "BankTransfer"
    /// Valeur par défaut: "CreditCard"
    /// </summary>
    public string PaymentMethod { get; set; } = "CreditCard";

    /// <summary>
    /// Indique si le paiement a réussi
    /// true = paiement accepté, false = paiement refusé/échoué
    /// </summary>
    public bool IsSuccessful { get; set; } = true;
}
