using System.Collections.Generic;
using System.Threading.Tasks;
using CarRentalApp.Core.Entities;
using CarRentalApp.Core.Interfaces;

namespace CarRentalApp.Services
{
    public class ClientService : IClientService
    {
        private readonly IRepository<Client> _clientRepository;

        public ClientService(IRepository<Client> clientRepository)
        {
            _clientRepository = clientRepository;
        }

        public async Task<IReadOnlyList<Client>> GetAllClientsAsync()
        {
            return await _clientRepository.GetAllAsync();
        }

        public async Task<Client?> GetByIdAsync(int id)
        {
            return await _clientRepository.GetByIdAsync(id);
        }

        public async Task<Client?> GetByEmailAsync(string email)
        {
            var clients = await _clientRepository.GetAsync(c => c.Email == email);
            return clients.FirstOrDefault();
        }

        public async Task AddAsync(Client client)
        {
            await _clientRepository.AddAsync(client);
        }

        public async Task UpdateAsync(Client client)
        {
            await _clientRepository.UpdateAsync(client);
        }

        public async Task DeleteAsync(int id)
        {
            var client = await _clientRepository.GetByIdAsync(id);
            if (client != null)
            {
                await _clientRepository.DeleteAsync(client);
            }
        }
    }
}
