using System.Collections.Generic;
using System.Threading.Tasks;
using CarRentalApp.Core.Entities;
using CarRentalApp.Core.Enums;
using CarRentalApp.Core.Interfaces;

namespace CarRentalApp.Services
{
    public class VehicleService : IVehicleService
    {
        private readonly IRepository<Vehicle> _vehicleRepository;

        public VehicleService(IRepository<Vehicle> vehicleRepository)
        {
            _vehicleRepository = vehicleRepository;
        }

        public async Task<IReadOnlyList<Vehicle>> GetAllVehiclesAsync()
        {
            return await _vehicleRepository.GetAsync(includeProperties: "VehicleType");
        }

        public async Task<IReadOnlyList<Vehicle>> GetAvailableVehiclesAsync()
        {
            return await _vehicleRepository.GetAsync(v => v.Status == VehicleStatus.Available, includeProperties: "VehicleType");
        }

        public async Task<Vehicle?> GetByIdAsync(int id)
        {
            var vehicles = await _vehicleRepository.GetAsync(v => v.Id == id, includeProperties: "VehicleType");
            return vehicles.FirstOrDefault();
        }

        public async Task AddAsync(Vehicle vehicle)
        {
            await _vehicleRepository.AddAsync(vehicle);
        }

        public async Task UpdateAsync(Vehicle vehicle)
        {
            await _vehicleRepository.UpdateAsync(vehicle);
        }

        public async Task DeleteAsync(int id)
        {
            var vehicle = await _vehicleRepository.GetByIdAsync(id);
            if (vehicle != null)
            {
                await _vehicleRepository.DeleteAsync(vehicle);
            }
        }
    }
}
