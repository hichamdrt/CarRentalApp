using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;
using CarRental.BackOffice.Services;

namespace CarRental.BackOffice.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly IAuthenticationService _authService;
    private readonly IServiceProvider _serviceProvider;

    [ObservableProperty]
    private string email = "admin@carrental.com";

    [ObservableProperty]
    private string password = "";

    [ObservableProperty]
    private string errorMessage = "";

    [ObservableProperty]
    private bool isBusy;

    public LoginViewModel(IAuthenticationService authService, IServiceProvider serviceProvider)
    {
        _authService = authService;
        _serviceProvider = serviceProvider;
    }

    [RelayCommand]
    private async Task LoginAsync(object? parameter)
    {
        ErrorMessage = "";
        IsBusy = true;

        try
        {
            // PasswordBox binding is tricky in MVVM, passing as parameter or using behavior is common.
            // For simplicity here, we assume Password is bound or passed. 
            // BUT: Standard PasswordBox doesn't bind to string for security. 
            // We'll update the View to pass the password from PasswordBox as a command parameter.
            
            // Handle PasswordBox passed as parameter (secure way)
            string pass = "";
            if (parameter is System.Windows.Controls.PasswordBox pb)
            {
                pass = pb.Password;
            }
            else if (parameter is string s)
            {
                pass = s;
            }
            else
            {
                pass = Password; // Fallback to property if set via code-behind
            }

            var user = await _authService.LoginAsync(Email, pass);

            if (user != null)
            {
                // Navigate to Main Window
                var mainWindow = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<MainWindow>(_serviceProvider);
                mainWindow.Show();
                
                // Close Login Window (this part needs View interaction, usually via an Interface or Event)
                // For now, we will handle "Close" in the View code-behind by subscribing to an event or similar.
                OnLoginSuccess?.Invoke();
            }
            else
            {
                // DEBUGGING: Show what was attempted
                #if DEBUG
                MessageBox.Show($"Debug: Email='{Email}', Pass='{pass}'\nUser Found? {(user != null)}", "Login Debug");
                #endif
                ErrorMessage = "Invalid credentials or not an Admin.";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    public event Action? OnLoginSuccess;
}
