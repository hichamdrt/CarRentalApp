using System.ComponentModel.DataAnnotations;
using CarRental.Core.Enums;

namespace CarRental.Core.Entities;

/// <summary>
/// Classe représentant un utilisateur de l'application (Client ou Admin)
/// Cette entité correspond à la table "Users" dans la base de données
/// </summary>
public class User
{
    /// <summary>
    /// Identifiant unique de l'utilisateur (Clé primaire auto-incrémentée)
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Prénom de l'utilisateur
    /// [Required] = champ obligatoire dans la base de données
    /// </summary>
    [Required]
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Nom de famille de l'utilisateur
    /// </summary>
    [Required]
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Adresse email (utilisée pour la connexion)
    /// [EmailAddress] = validation automatique du format email
    /// </summary>
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Mot de passe hashé (sécurisé)
    /// Note: Dans une vraie application, utiliser BCrypt ou similaire pour hasher
    /// </summary>
    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// Numéro de téléphone (optionnel)
    /// Le "?" indique que cette propriété peut être null
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Rôle de l'utilisateur (Admin = 0, Client = 1)
    /// Valeur par défaut: Client
    /// </summary>
    public UserRole Role { get; set; } = UserRole.Client;
    
    /// <summary>
    /// Navigation Property: Liste de toutes les réservations de cet utilisateur
    /// Entity Framework utilise cette propriété pour créer la relation One-to-Many
    /// Un utilisateur peut avoir PLUSIEURS réservations
    /// </summary>
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
