namespace CarRental.Core.Enums;

/// <summary>
/// Énumération définissant les rôles d'utilisateur dans l'application
/// Les valeurs numériques sont: Admin = 0, Client = 1
/// </summary>
public enum UserRole
{
    /// <summary>
    /// Administrateur: Accès au Back-Office (application WPF)
    /// Peut gérer les véhicules, clients, réservations
    /// Exemple: admin@carrental.com
    /// </summary>
    Admin,
    
    /// <summary>
    /// Client: Accès au Front-Office (application Web)
    /// Peut réserver des véhicules, consulter son historique
    /// </summary>
    Client
}
