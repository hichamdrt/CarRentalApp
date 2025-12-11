using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CarRental.BackOffice.Services;
using CarRental.Core.Entities;
using CarRental.Core.Enums;
using System.Collections.ObjectModel;
using System.Windows;
using Microsoft.Win32;

namespace CarRental.BackOffice.ViewModels;

public partial class BookingListViewModel : ObservableObject
{
    private readonly IBookingService _bookingService;
    private readonly IServiceProvider _serviceProvider;

    [ObservableProperty]
    private ObservableCollection<Booking> bookings;

    [ObservableProperty]
    private Booking? selectedBooking;

    public BookingListViewModel(IBookingService bookingService, IServiceProvider serviceProvider)
    {
        _bookingService = bookingService;
        _serviceProvider = serviceProvider;
        Bookings = new ObservableCollection<Booking>();
        
        // Initial Load
        _ = LoadBookingsAsync();
    }

    [RelayCommand] // Added [RelayCommand] attribute to generate ExportCommand
    private void ExportBookings()
    {
        var saveDialog = new SaveFileDialog
        {
            Filter = "CSV Files (*.csv)|*.csv",
            FileName = $"Bookings_{DateTime.Now:yyyyMMdd}.csv"
        };

        if (saveDialog.ShowDialog() == true)
        {
            // Ideally inject IExportService, for now simplified logic or assume service usage
            // Since we can't easily change ctor signature without affecting DI everywhere in this snippet flow, 
            // I will implement internal export logic here or use the service if I injected it.
            // Let's rely on the service injection.
            try 
            {
               var exportService = ((App)Application.Current).Services.GetService(typeof(IExportService)) as IExportService;
               exportService?.ExportBookingsToCsv(Bookings, saveDialog.FileName);
               MessageBox.Show("Export successful!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public async Task LoadBookingsAsync()
    {
        Bookings.Clear();
        var list = await _bookingService.GetAllAsync();
        foreach (var item in list)
        {
            Bookings.Add(item);
        }
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        if (SelectedBooking == null) return;
        
        if (SelectedBooking.Status == BookingStatus.Cancelled) return;

        var result = MessageBox.Show($"Cancel booking for {SelectedBooking.User?.LastName}?", 
            "Confirm Cancel", MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            await _bookingService.CancelBookingAsync(SelectedBooking.Id);
            await LoadBookingsAsync();
        }
    }

    [RelayCommand]
    private async Task ConfirmAsync()
    {
        if (SelectedBooking == null) return;
        
        if (SelectedBooking.Status != BookingStatus.Pending) return;

        await _bookingService.ConfirmBookingAsync(SelectedBooking.Id);
        await LoadBookingsAsync();
    }
    
    [RelayCommand]
    private async Task CompleteAsync()
    {
        if (SelectedBooking == null) return;
        
        if (SelectedBooking.Status != BookingStatus.Confirmed) return;

        await _bookingService.CompleteBookingAsync(SelectedBooking.Id);
        await LoadBookingsAsync();
    }
}
