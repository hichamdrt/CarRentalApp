using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using CarRentalApp.Core.Entities;
using CarRentalApp.Core.Enums;
using CarRentalApp.Core.Interfaces;

namespace CarRentalApp.BackOffice.ViewModels
{
    public class AddVehicleViewModel : ViewModelBase
    {
        private readonly IVehicleService _vehicleService;
        private readonly MainViewModel _mainViewModel;
        private readonly IRepository<VehicleType> _vehicleTypeRepository;

        public Vehicle Vehicle { get; } = new Vehicle();
        public ObservableCollection<VehicleType> VehicleTypes { get; } = new ObservableCollection<VehicleType>();

        private VehicleType _selectedVehicleType;
        public VehicleType SelectedVehicleType
        {
            get => _selectedVehicleType;
            set
            {
                if (SetProperty(ref _selectedVehicleType, value))
                {
                    Vehicle.VehicleTypeId = value?.Id ?? 0;
                }
            }
        }

        public AddVehicleViewModel(IVehicleService vehicleService, IRepository<VehicleType> vehicleTypeRepository, MainViewModel mainViewModel)
        {
            _vehicleService = vehicleService;
            _vehicleTypeRepository = vehicleTypeRepository;
            _mainViewModel = mainViewModel;

            SaveCommand = new AsyncRelayCommand(SaveAsync);
            CancelCommand = new RelayCommand(Cancel);

            LoadVehicleTypesCommand = new AsyncRelayCommand(LoadVehicleTypesAsync);
            LoadVehicleTypesCommand.Execute(null);
        }

        public IAsyncRelayCommand SaveCommand { get; }
        public IRelayCommand CancelCommand { get; }
        public IAsyncRelayCommand LoadVehicleTypesCommand { get; }

        private async Task LoadVehicleTypesAsync()
        {
            var types = await _vehicleTypeRepository.GetAllAsync();
            foreach (var type in types)
            {
                VehicleTypes.Add(type);
            }
        }

        private async Task SaveAsync()
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(Vehicle.Brand) || string.IsNullOrWhiteSpace(Vehicle.Model))
                return;

            Vehicle.Status = VehicleStatus.Available;
            await _vehicleService.AddAsync(Vehicle);
            
            // Navigate back to list
            _mainViewModel.CurrentViewModel = new VehicleListViewModel(_vehicleService, _mainViewModel);
        }

        private void Cancel()
        {
            _mainViewModel.CurrentViewModel = new VehicleListViewModel(_vehicleService, _mainViewModel);
        }
    }
}
