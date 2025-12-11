using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;

namespace CarRental.BackOffice.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string title = "Car Rental Management";

    [ObservableProperty]
    private object currentView;
    
    private readonly IServiceProvider _serviceProvider;

    public MainViewModel(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        // Default View
        CurrentView = _serviceProvider.GetRequiredService<VehicleListViewModel>();
    }

    [RelayCommand]
    private void NavigateToDashboard()
    {
        CurrentView = _serviceProvider.GetRequiredService<DashboardViewModel>();
    }

    [RelayCommand]
    private void NavigateToVehicles()
    {
        CurrentView = _serviceProvider.GetRequiredService<VehicleListViewModel>();
    }

    [RelayCommand]
    private void NavigateToUsers()
    {
        CurrentView = _serviceProvider.GetRequiredService<UserListViewModel>();
    }

    [RelayCommand]
    private void NavigateToBookings()
    {
        CurrentView = _serviceProvider.GetRequiredService<BookingListViewModel>();
    }
}
