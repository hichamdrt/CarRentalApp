using System;
using System.Collections.Generic;

namespace CarRentalApp.Core.Entities
{
    public class VehicleType : BaseEntity
    {
        public string Name { get; set; } = string.Empty; // e.g., SUV, Sedan, Truck
        public string Description { get; set; } = string.Empty;
        public decimal BasePricePerDay { get; set; }
        
        // Navigation property
        public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
    }
}
