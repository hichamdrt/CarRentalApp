using CommunityToolkit.Mvvm.Input;
using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using CarRentalApp.Core.Interfaces;
using System;

namespace CarRentalApp.BackOffice.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly IServiceProvider _serviceProvider;
        private ViewModelBase _currentViewModel;

        public ViewModelBase CurrentViewModel
        {
            get => _currentViewModel;
            set => SetProperty(ref _currentViewModel, value);
        }

        public ICommand NavigateDashboardCommand { get; }
        public ICommand NavigateVehiclesCommand { get; }

        public MainViewModel(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            
            NavigateDashboardCommand = new RelayCommand(NavigateToDashboard);
            NavigateVehiclesCommand = new RelayCommand(NavigateToVehicles);

            // Default view
            NavigateToDashboard();
        }

        private void NavigateToDashboard()
        {
            var vehicleService = _serviceProvider.GetRequiredService<IVehicleService>();
            var rentalService = _serviceProvider.GetRequiredService<IRentalService>();
            CurrentViewModel = new DashboardViewModel(vehicleService, rentalService);
        }

        private void NavigateToVehicles()
        {
            var vehicleService = _serviceProvider.GetRequiredService<IVehicleService>();
            CurrentViewModel = new VehicleListViewModel(vehicleService, this);
        }
    }
}
