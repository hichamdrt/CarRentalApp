using CarRental.Core.Entities;

namespace CarRental.BackOffice.Services;

public interface IVehicleService
{
    Task<IEnumerable<Vehicle>> GetAllAsync();
    Task<Vehicle?> GetByIdAsync(int id);
    Task AddAsync(Vehicle vehicle);
    Task UpdateAsync(Vehicle vehicle);
    Task DeleteAsync(int id);
    Task<IEnumerable<VehicleType>> GetVehicleTypesAsync();
}
