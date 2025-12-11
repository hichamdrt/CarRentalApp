using System.Collections.Generic;
using System.Threading.Tasks;
using CarRentalApp.Core.Entities;

namespace CarRentalApp.Core.Interfaces
{
    public interface IClientService
    {
        Task<IReadOnlyList<Client>> GetAllClientsAsync();
        Task<Client?> GetByIdAsync(int id);
        Task<Client?> GetByEmailAsync(string email);
        Task AddAsync(Client client);
        Task UpdateAsync(Client client);
        Task DeleteAsync(int id);
    }
}
