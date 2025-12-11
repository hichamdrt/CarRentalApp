using System;
using System.Threading.Tasks;
using CarRentalApp.Core.Entities;
using CarRentalApp.Core.Interfaces;

namespace CarRentalApp.Services
{
    public class UserService : IUserService
    {
        private readonly IRepository<User> _userRepository;

        public UserService(IRepository<User> userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User?> AuthenticateAsync(string email, string password)
        {
            var users = await _userRepository.GetAsync(u => u.Email == email);
            var user = users.FirstOrDefault();

            if (user == null)
                return null;

            // In a real app, verify password hash. For now, simple comparison (assuming plain text for demo or simple hash)
            // Ideally use a PasswordHasher service
            if (user.PasswordHash == password) 
                return user;

            return null;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            var users = await _userRepository.GetAsync(u => u.Email == email);
            return users.FirstOrDefault();
        }

        public async Task RegisterAsync(User user, string password)
        {
            // Hash password here
            user.PasswordHash = password; 
            await _userRepository.AddAsync(user);
        }

        public async Task UpdateAsync(User user)
        {
            await _userRepository.UpdateAsync(user);
        }

        public async Task DeleteAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user != null)
            {
                await _userRepository.DeleteAsync(user);
            }
        }
    }
}
