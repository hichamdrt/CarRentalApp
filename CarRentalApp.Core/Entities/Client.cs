using System;
using System.Collections.Generic;

namespace CarRentalApp.Core.Entities
{
    public class Client : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string DriverLicenseNumber { get; set; } = string.Empty;
        
        // Navigation property
        public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
    }
}
