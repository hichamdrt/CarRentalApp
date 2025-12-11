using CarRental.Core.Entities;
using System.IO;

namespace CarRental.BackOffice.Services;

public interface IExportService
{
    void ExportBookingsToCsv(IEnumerable<Booking> bookings, string filePath);
}

public class ExportService : IExportService
{
    public void ExportBookingsToCsv(IEnumerable<Booking> bookings, string filePath)
    {
        var lines = new List<string>();
        lines.Add("Id,Customer,Vehicle,StartDate,EndDate,TotalPrice,Status");

        foreach (var b in bookings)
        {
            var customer = b.User != null ? $"{b.User.FirstName} {b.User.LastName}" : "N/A";
            var vehicle = b.Vehicle != null ? $"{b.Vehicle.Brand} {b.Vehicle.Model}" : "N/A";
            
            lines.Add($"{b.Id},{customer},{vehicle},{b.StartDate:d},{b.EndDate:d},{b.TotalPrice},{b.Status}");
        }

        File.WriteAllLines(filePath, lines);
    }
}
