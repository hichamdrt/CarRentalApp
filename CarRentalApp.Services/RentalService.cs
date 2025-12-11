using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CarRentalApp.Core.Entities;
using CarRentalApp.Core.Enums;
using CarRentalApp.Core.Interfaces;

namespace CarRentalApp.Services
{
    public class RentalService : IRentalService
    {
        private readonly IRepository<Rental> _rentalRepository;
        private readonly IRepository<Vehicle> _vehicleRepository;

        public RentalService(IRepository<Rental> rentalRepository, IRepository<Vehicle> vehicleRepository)
        {
            _rentalRepository = rentalRepository;
            _vehicleRepository = vehicleRepository;
        }

        public async Task<IReadOnlyList<Rental>> GetAllRentalsAsync()
        {
            return await _rentalRepository.GetAsync(includeProperties: "Client,Vehicle");
        }

        public async Task<Rental?> GetByIdAsync(int id)
        {
            var rentals = await _rentalRepository.GetAsync(r => r.Id == id, includeProperties: "Client,Vehicle,Payment");
            return rentals.FirstOrDefault();
        }

        public async Task<IReadOnlyList<Rental>> GetByClientIdAsync(int clientId)
        {
            return await _rentalRepository.GetAsync(r => r.ClientId == clientId, includeProperties: "Vehicle");
        }

        public async Task CreateRentalAsync(Rental rental)
        {
            // Check vehicle availability
            var vehicle = await _vehicleRepository.GetByIdAsync(rental.VehicleId);
            if (vehicle == null || vehicle.Status != VehicleStatus.Available)
            {
                throw new InvalidOperationException("Vehicle is not available.");
            }

            rental.Status = RentalStatus.Pending;
            rental.TotalPrice = (decimal)(rental.EndDate - rental.StartDate).TotalDays * vehicle.VehicleType.BasePricePerDay; // Simplified calculation

            await _rentalRepository.AddAsync(rental);

            // Update vehicle status
            vehicle.Status = VehicleStatus.Reserved;
            await _vehicleRepository.UpdateAsync(vehicle);
        }

        public async Task UpdateRentalAsync(Rental rental)
        {
            await _rentalRepository.UpdateAsync(rental);
        }

        public async Task CancelRentalAsync(int id)
        {
            var rental = await GetByIdAsync(id);
            if (rental != null)
            {
                rental.Status = RentalStatus.Cancelled;
                await _rentalRepository.UpdateAsync(rental);

                // Free up vehicle
                var vehicle = await _vehicleRepository.GetByIdAsync(rental.VehicleId);
                if (vehicle != null)
                {
                    vehicle.Status = VehicleStatus.Available;
                    await _vehicleRepository.UpdateAsync(vehicle);
                }
            }
        }

        public async Task CompleteRentalAsync(int id)
        {
            var rental = await GetByIdAsync(id);
            if (rental != null)
            {
                rental.Status = RentalStatus.Completed;
                await _rentalRepository.UpdateAsync(rental);

                // Free up vehicle
                var vehicle = await _vehicleRepository.GetByIdAsync(rental.VehicleId);
                if (vehicle != null)
                {
                    vehicle.Status = VehicleStatus.Available;
                    await _vehicleRepository.UpdateAsync(vehicle);
                }
            }
        }
    }
}
