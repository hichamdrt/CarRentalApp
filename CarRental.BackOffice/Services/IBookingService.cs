using CarRental.Core.Entities;

namespace CarRental.BackOffice.Services;

public interface IBookingService
{
    Task<IEnumerable<Booking>> GetAllAsync();
    Task<Booking?> GetByIdAsync(int id);
    Task CancelBookingAsync(int id);
    Task ConfirmBookingAsync(int id);
    Task CompleteBookingAsync(int id);
}
