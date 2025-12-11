using System;

namespace CarRentalApp.Core.Entities
{
    public class Maintenance : BaseEntity
    {
        public string Description { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal Cost { get; set; }
        
        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; } = null!;
    }
}
