using System.IO;
using System.Windows;
using CarRental.BackOffice.Services;
using CarRental.BackOffice.ViewModels;
using CarRental.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CarRental.BackOffice;

public partial class App : Application
{
    public IServiceProvider? Services { get; private set; }
    public IConfiguration? Configuration { get; private set; }

    private void ConfigureServices(IServiceCollection services)
    {
        // Database
        services.AddDbContext<CarRentalDbContext>(options =>
            options.UseSqlServer(Configuration!.GetConnectionString("DefaultConnection")));

        // Authentication Service
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        
        // Data Services
        services.AddScoped<IVehicleService, VehicleService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IExportService, ExportService>(); // NEW

        // Views
        services.AddSingleton<MainWindow>();
        services.AddTransient<Views.LoginView>();
        services.AddTransient<Views.VehicleEditorView>();
        services.AddTransient<Views.UserEditorView>();
        services.AddTransient<Views.BookingListView>();

        // ViewModels
        services.AddSingleton<MainViewModel>();
        services.AddTransient<LoginViewModel>();
        services.AddTransient<VehicleListViewModel>();
        services.AddTransient<VehicleViewModel>();
        services.AddTransient<UserListViewModel>();
        services.AddTransient<UserViewModel>();
        services.AddTransient<BookingListViewModel>();
        services.AddTransient<DashboardViewModel>(); // NEW
        
        services.AddTransient<Views.DashboardView>(); // NEW
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        try
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            Configuration = builder.Build();

            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);

            Services = serviceCollection.BuildServiceProvider();

            // Ensure Database is created and Seeded
            using (var scope = Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<CarRentalDbContext>();
                try
                {
                    context.Database.EnsureCreated();
                    // Double check admin exists, if not add it (in case EnsureCreated didn't trigger seed because DB existed)
                    var adminEmail = "admin@carrental.com";
                    if (!context.Users.Any(u => u.Email == adminEmail))
                    {
                        context.Users.Add(new CarRental.Core.Entities.User
                        {
                            FirstName = "Admin",
                            LastName = "System",
                            Email = adminEmail,
                            PasswordHash = "admin123",
                            Role = CarRental.Core.Enums.UserRole.Admin
                        });
                        context.SaveChanges();
                    }
                }
                catch (Exception dbEx)
                {
                     MessageBox.Show($"Database Error: {dbEx.Message}", "DB Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }

            // Show Login View first
            var loginView = Services.GetRequiredService<Views.LoginView>();
            loginView.Show();
        }
        catch (Exception ex)
        {
             MessageBox.Show($"Startup Error: {ex.Message} \n\nStack: {ex.StackTrace}", "Critical Error", MessageBoxButton.OK, MessageBoxImage.Error);
             Shutdown(1);
        }
        
        base.OnStartup(e);
    }
}
