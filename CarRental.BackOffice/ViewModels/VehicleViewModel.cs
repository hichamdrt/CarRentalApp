using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CarRental.BackOffice.Services;
using CarRental.Core.Entities;
using System.Collections.ObjectModel;
using System.Windows;

namespace CarRental.BackOffice.ViewModels;

public partial class VehicleViewModel : ObservableObject
{
    private readonly IVehicleService _vehicleService;
    private readonly Action _onSave;

    [ObservableProperty]
    private Vehicle vehicle;

    [ObservableProperty]
    private ObservableCollection<VehicleType> vehicleTypes;

    [ObservableProperty]
    private VehicleType? selectedVehicleType;

    public VehicleViewModel(IVehicleService vehicleService, Vehicle? existingVehicle = null, Action? onSave = null)
    {
        _vehicleService = vehicleService;
        _onSave = onSave ?? (() => {});
        Vehicle = existingVehicle ?? new Vehicle();
        VehicleTypes = new ObservableCollection<VehicleType>();

        // Load types and setup
        LoadDataAsync();
    }

    private async void LoadDataAsync()
    {
        var types = await _vehicleService.GetVehicleTypesAsync();
        foreach (var type in types)
        {
            VehicleTypes.Add(type);
        }

        if (Vehicle.VehicleTypeId != 0)
        {
            SelectedVehicleType = VehicleTypes.FirstOrDefault(t => t.Id == Vehicle.VehicleTypeId);
        }
        else if (VehicleTypes.Any())
        {
             SelectedVehicleType = VehicleTypes.First();
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (SelectedVehicleType == null)
        {
            MessageBox.Show("Please select a vehicle type.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Vehicle.VehicleTypeId = SelectedVehicleType.Id;

        if (Vehicle.Id == 0)
        {
            await _vehicleService.AddAsync(Vehicle);
        }
        else
        {
            await _vehicleService.UpdateAsync(Vehicle);
        }

        _onSave.Invoke();
    }

    [RelayCommand]
    private void Cancel(Window window)
    {
        window?.Close();
    }
}
