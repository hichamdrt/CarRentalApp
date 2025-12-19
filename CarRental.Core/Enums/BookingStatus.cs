namespace CarRental.Core.Enums;

/// <summary>
/// Énumération définissant les statuts possibles d'une réservation
/// Les valeurs numériques sont: Pending = 0, Confirmed = 1, Cancelled = 2, Completed = 3
/// </summary>
public enum BookingStatus
{
    /// <summary>
    /// En attente: La réservation est créée mais pas encore payée
    /// État initial lors de la création d'une réservation
    /// </summary>
    Pending,
    
    /// <summary>
    /// Confirmée: La réservation a été payée et validée
    /// Le client reçoit un email de confirmation avec QR code
    /// </summary>
    Confirmed,
    
    /// <summary>
    /// Annulée: La réservation a été annulée par le client ou l'admin
    /// Le véhicule redevient disponible
    /// </summary>
    Cancelled,
    
    /// <summary>
    /// Terminée: La location est terminée, le véhicule a été rendu
    /// État final d'une réservation réussie
    /// </summary>
    Completed
}
