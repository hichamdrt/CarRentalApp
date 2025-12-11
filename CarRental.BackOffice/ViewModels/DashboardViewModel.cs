using CommunityToolkit.Mvvm.ComponentModel;
using CarRental.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using CarRental.Core.Entities;
using CarRental.Core.Enums;

namespace CarRental.BackOffice.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly CarRentalDbContext _context;

    [ObservableProperty]
    private decimal totalRevenue;

    [ObservableProperty]
    private int totalVehicles;

    [ObservableProperty]
    private int rentedVehicles;

    [ObservableProperty]
    private int pendingBookings;

    [ObservableProperty]
    private ObservableCollection<Booking> recentBookings;

    public DashboardViewModel(CarRentalDbContext context)
    {
        _context = context;
        RecentBookings = new ObservableCollection<Booking>();
        LoadStatsAsync();
    }

    public async Task LoadStatsAsync()
    {
        try
        {
            // KPIs
            TotalRevenue = await _context.Bookings
                .Where(b => b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Completed)
                .SumAsync(b => b.TotalPrice);

            TotalVehicles = await _context.Vehicles.CountAsync();
            
            RentedVehicles = await _context.Bookings
                .Where(b => b.StartDate <= DateTime.Now && b.EndDate >= DateTime.Now && b.Status == BookingStatus.Confirmed)
                .CountAsync();

            PendingBookings = await _context.Bookings
                .CountAsync(b => b.Status == BookingStatus.Pending);

            // Recent Activity
            var recentList = await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Vehicle)
                .OrderByDescending(b => b.CreatedAt)
                .Take(5)
                .ToListAsync();

            RecentBookings.Clear();
            foreach (var item in recentList)
            {
                RecentBookings.Add(item);
            }
        }
        catch (Exception ex)
        {
            // In a real app, log calling a logging service or show a notification
            // For now, we just avoid the crash.
            System.Diagnostics.Debug.WriteLine($"Error loading dashboard: {ex.Message}");
        }
    }
}
