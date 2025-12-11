using CommunityToolkit.Mvvm.Input;
using CarRentalApp.Core.Entities;
using CarRentalApp.Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using CarRentalApp.BackOffice;

namespace CarRentalApp.BackOffice.ViewModels
{
    public class VehicleListViewModel : ViewModelBase
    {
        private readonly IVehicleService _vehicleService;
        private readonly MainViewModel _mainViewModel;

        public ObservableCollection<Vehicle> Vehicles { get; } = new ObservableCollection<Vehicle>();

        public VehicleListViewModel(IVehicleService vehicleService, MainViewModel mainViewModel)
        {
            _vehicleService = vehicleService;
            _mainViewModel = mainViewModel;
            LoadVehiclesCommand = new AsyncRelayCommand(LoadVehiclesAsync);
            AddVehicleCommand = new RelayCommand(AddVehicle);
            LoadVehiclesCommand.Execute(null);
        }

        public IAsyncRelayCommand LoadVehiclesCommand { get; }
        public IRelayCommand AddVehicleCommand { get; }

        private async Task LoadVehiclesAsync()
        {
            Vehicles.Clear();
            var vehicles = await _vehicleService.GetAllVehiclesAsync();
            foreach (var vehicle in vehicles)
            {
                Vehicles.Add(vehicle);
            }
        }

        private void AddVehicle()
        {
            var vehicleTypeRepo = ((App)System.Windows.Application.Current).Host.Services.GetRequiredService<IRepository<VehicleType>>();
            _mainViewModel.CurrentViewModel = new AddVehicleViewModel(_vehicleService, vehicleTypeRepo, _mainViewModel);
        }
    }
}
