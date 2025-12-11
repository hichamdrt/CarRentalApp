using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRental.Core.Entities;

public class Vehicle
{
    public int Id { get; set; }

    [Required]
    public string Brand { get; set; } = string.Empty;

    [Required]
    public string Model { get; set; } = string.Empty;

    [Required]
    public string LicensePlate { get; set; } = string.Empty;

    public int Year { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal DailyRate { get; set; }

    public bool IsAvailable { get; set; } = true;

    public string? ImageUrl { get; set; }

    public int VehicleTypeId { get; set; }

    public VehicleType? VehicleType { get; set; } // Nullable because it's set by EF

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public string FullName => $"{Brand} {Model}";
}
