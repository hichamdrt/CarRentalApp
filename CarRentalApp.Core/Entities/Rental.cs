using System;
using CarRentalApp.Core.Enums;

namespace CarRentalApp.Core.Entities
{
    public class Rental : BaseEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalPrice { get; set; }
        public RentalStatus Status { get; set; } = RentalStatus.Pending;
        public string? Notes { get; set; }

        public int ClientId { get; set; }
        public Client Client { get; set; } = null!;

        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; } = null!;

        public Payment? Payment { get; set; }
    }
}
