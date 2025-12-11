using System.Collections.Generic;
using System.Threading.Tasks;
using CarRentalApp.Core.Entities;

namespace CarRentalApp.Core.Interfaces
{
    public interface IRentalService
    {
        Task<IReadOnlyList<Rental>> GetAllRentalsAsync();
        Task<Rental?> GetByIdAsync(int id);
        Task<IReadOnlyList<Rental>> GetByClientIdAsync(int clientId);
        Task CreateRentalAsync(Rental rental);
        Task UpdateRentalAsync(Rental rental);
        Task CancelRentalAsync(int id);
        Task CompleteRentalAsync(int id);
    }
}
