using System.ComponentModel.DataAnnotations;
using CarRental.Core.Enums;

namespace CarRental.Core.Entities;

public class User
{
    public int Id { get; set; }

    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty; // In a real app, hash this.

    public string? PhoneNumber { get; set; }

    public UserRole Role { get; set; } = UserRole.Client;
    
    // Navigation properties can be added if needed, e.g. Bookings
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
