using System.ComponentModel.DataAnnotations;

namespace CarRentalApp.FrontOffice.Models
{
    public class BookRentalViewModel
    {
        public int VehicleId { get; set; }
        public string VehicleBrand { get; set; } = string.Empty;
        public string VehicleModel { get; set; } = string.Empty;
        public decimal PricePerDay { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        public decimal TotalPrice => (decimal)(EndDate - StartDate).TotalDays * PricePerDay;
    }
}
