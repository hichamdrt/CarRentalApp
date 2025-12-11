using System.Threading.Tasks;
using CarRentalApp.Core.Entities;

namespace CarRentalApp.Core.Interfaces
{
    public interface IUserService
    {
        Task<User?> AuthenticateAsync(string email, string password);
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByEmailAsync(string email);
        Task RegisterAsync(User user, string password);
        Task UpdateAsync(User user);
        Task DeleteAsync(int id);
    }
}
