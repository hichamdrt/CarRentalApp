using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CarRental.BackOffice.Services;
using CarRental.Core.Entities;
using System.Collections.ObjectModel;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;

namespace CarRental.BackOffice.ViewModels;

public partial class VehicleListViewModel : ObservableObject
{
    private readonly IVehicleService _vehicleService;
    private readonly IServiceProvider _serviceProvider;

    [ObservableProperty]
    private ObservableCollection<Vehicle> vehicles;

    [ObservableProperty]
    private Vehicle? selectedVehicle;

    public VehicleListViewModel(IVehicleService vehicleService, IServiceProvider serviceProvider)
    {
        _vehicleService = vehicleService;
        _serviceProvider = serviceProvider;
        Vehicles = new ObservableCollection<Vehicle>();
        
        LoadVehiclesAsync();
    }

    public async Task LoadVehiclesAsync()
    {
        Vehicles.Clear();
        var list = await _vehicleService.GetAllAsync();
        foreach (var item in list)
        {
            Vehicles.Add(item);
        }
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (SelectedVehicle == null) return;
        
        var result = MessageBox.Show($"Are you sure you want to delete {SelectedVehicle.FullName}?", 
            "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            await _vehicleService.DeleteAsync(SelectedVehicle.Id);
            await LoadVehiclesAsync();
        }
    }

    [RelayCommand]
    private void Add()
    {
        OpenEditor(null);
    }

    [RelayCommand]
    private void Edit()
    {
        if (SelectedVehicle == null) return;
        OpenEditor(SelectedVehicle);
    }

    private void OpenEditor(Vehicle? vehicle)
    {
        // For simplicity, instantiating the view via DI manually or Factory pattern would be better.
        // Here we'll create the ViewModel manually to inject dependencies and pass the model.
        
        var vm = new VehicleViewModel(_vehicleService, vehicle, async () => 
        {
            await LoadVehiclesAsync();
            // Close window logic would be here if we kept reference
        });

        // We need a View for this. 
        // Using a simple pattern: resolve view from DI if possible or new it up.
        // But VehicleViewModel has specific state (the vehicle). 
        // Let's assume we have a VehicleEditorView that takes the VM in constructor or we set DataContext.

        var view = _serviceProvider.GetRequiredService<Views.VehicleEditorView>();
        view.DataContext = vm;
        
        // Handle closing
        if (view is Window window)
        {
            // Update ViewModel Cancel command or OnSave callback to close this window
             // For now, simpler approach: ViewModel triggers action. 
             // Ideally use a Messenger or NavigationService.
             
             // Check VehicleViewModel implementation for Close logic override or event?
             // Actually, we passed onSave action which reloads list. We also need to close the window.
             // Let's modify OnSave to just handle logic, view code behind handles Close?
             // Or better:
             
             vm.PropertyChanged += (s, e) => { /* Watch for close request? */ };
             
             window.ShowDialog();
        }
    }
}
