using System.ComponentModel.DataAnnotations;

namespace CarRental.Core.Entities;

public class VehicleType
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty; // e.g., Sedan, SUV, Luxury

    public string? Description { get; set; }

    // Navigation property
    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
