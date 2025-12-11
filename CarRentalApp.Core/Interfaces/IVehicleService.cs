using System.Collections.Generic;
using System.Threading.Tasks;
using CarRentalApp.Core.Entities;

namespace CarRentalApp.Core.Interfaces
{
    public interface IVehicleService
    {
        Task<IReadOnlyList<Vehicle>> GetAllVehiclesAsync();
        Task<IReadOnlyList<Vehicle>> GetAvailableVehiclesAsync();
        Task<Vehicle?> GetByIdAsync(int id);
        Task AddAsync(Vehicle vehicle);
        Task UpdateAsync(Vehicle vehicle);
        Task DeleteAsync(int id);
    }
}
