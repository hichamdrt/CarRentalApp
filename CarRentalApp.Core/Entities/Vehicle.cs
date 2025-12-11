using System;
using System.Collections.Generic;
using CarRentalApp.Core.Enums;

namespace CarRentalApp.Core.Entities
{
    public class Vehicle : BaseEntity
    {
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string LicensePlate { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public int Mileage { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public VehicleStatus Status { get; set; } = VehicleStatus.Available;

        public int VehicleTypeId { get; set; }
        public VehicleType VehicleType { get; set; } = null!;

        public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
        public ICollection<Maintenance> Maintenances { get; set; } = new List<Maintenance>();
    }
}
