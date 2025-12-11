using CarRental.BackOffice.Services;
using CarRental.Core.Entities;
using CarRental.Core.Enums;
using CarRental.Data;
using Microsoft.EntityFrameworkCore;

namespace CarRental.BackOffice.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly CarRentalDbContext _context;

    public User? CurrentUser { get; private set; }

    public AuthenticationService(CarRentalDbContext context)
    {
        _context = context;
    }

    public async Task<User?> LoginAsync(string email, string password)
    {
        // Simple plain-text check for demo. In real app, verify hash.
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email && u.PasswordHash == password);

        if (user != null && user.Role == UserRole.Admin)
        {
            CurrentUser = user;
            return user;
        }

        return null;
    }

    public void Logout()
    {
        CurrentUser = null;
    }
}
