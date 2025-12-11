using System.ComponentModel.DataAnnotations;

namespace CarRental.FrontOffice.Models;

public class PaymentViewModel
{
    public int BookingId { get; set; }
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "Le nom du titulaire est requis")]
    [Display(Name = "Nom sur la carte")]
    public string CardHolderName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le numéro de carte est requis")]
    [Display(Name = "Numéro de carte")]
    public string CardNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "La date d'expiration est requise")]
    [Display(Name = "Date d'expiration (MM/YY)")]
    public string ExpirationDate { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le CVV est requis")]
    public string CVV { get; set; } = string.Empty;
}
