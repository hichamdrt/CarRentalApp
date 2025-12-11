using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using CarRentalApp.Core.Interfaces;

namespace CarRentalApp.BackOffice.ViewModels
{
    public class DashboardViewModel : ViewModelBase
    {
        private readonly IVehicleService _vehicleService;
        private readonly IRentalService _rentalService;

        private int _totalVehicles;
        public int TotalVehicles
        {
            get => _totalVehicles;
            set => SetProperty(ref _totalVehicles, value);
        }

        private int _activeRentals;
        public int ActiveRentals
        {
            get => _activeRentals;
            set => SetProperty(ref _activeRentals, value);
        }

        public DashboardViewModel(IVehicleService vehicleService, IRentalService rentalService)
        {
            _vehicleService = vehicleService;
            _rentalService = rentalService;
            LoadDataCommand = new AsyncRelayCommand(LoadDataAsync);
            LoadDataCommand.Execute(null);
        }

        public IAsyncRelayCommand LoadDataCommand { get; }

        private async Task LoadDataAsync()
        {
            var vehicles = await _vehicleService.GetAllVehiclesAsync();
            TotalVehicles = vehicles.Count;

            var rentals = await _rentalService.GetAllRentalsAsync();
            ActiveRentals = rentals.Count(r => r.Status == Core.Enums.RentalStatus.Ongoing || r.Status == Core.Enums.RentalStatus.Confirmed);
        }
    }
}
