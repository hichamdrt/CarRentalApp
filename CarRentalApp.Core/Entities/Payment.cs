using System;
using CarRentalApp.Core.Enums;

namespace CarRentalApp.Core.Entities
{
    public class Payment : BaseEntity
    {
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; } = string.Empty; // Credit Card, Cash, etc.
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        public int RentalId { get; set; }
        public Rental Rental { get; set; } = null!;
    }
}
