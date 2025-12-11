using CarRental.Core.Entities;
using CarRental.Core.Enums;
using CarRental.Data;
using Microsoft.EntityFrameworkCore;

namespace CarRental.BackOffice.Services;

public class BookingService : IBookingService
{
    private readonly CarRentalDbContext _context;

    public BookingService(CarRentalDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Booking>> GetAllAsync()
    {
        return await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Vehicle)
            .ThenInclude(v => v.VehicleType)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<Booking?> GetByIdAsync(int id)
    {
        return await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Vehicle)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task CancelBookingAsync(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking != null && booking.Status != BookingStatus.Cancelled)
        {
            booking.Status = BookingStatus.Cancelled;
            // Potentially make vehicle available again if it was reserved? 
            // Simplified logic: availability is checked by date range usually.
            await _context.SaveChangesAsync();
        }
    }

    public async Task ConfirmBookingAsync(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking != null && booking.Status == BookingStatus.Pending)
        {
            booking.Status = BookingStatus.Confirmed;
            await _context.SaveChangesAsync();
        }
    }

    public async Task CompleteBookingAsync(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking != null && booking.Status == BookingStatus.Confirmed)
        {
            booking.Status = BookingStatus.Completed;
            await _context.SaveChangesAsync();
        }
    }
}
