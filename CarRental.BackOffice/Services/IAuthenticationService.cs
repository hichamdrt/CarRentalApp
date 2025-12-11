using CarRental.Core.Entities;

namespace CarRental.BackOffice.Services;

public interface IAuthenticationService
{
    Task<User?> LoginAsync(string email, string password);
    User? CurrentUser { get; }
    void Logout();
}
