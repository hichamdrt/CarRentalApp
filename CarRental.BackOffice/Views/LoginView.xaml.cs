using System.Windows;
using CarRental.BackOffice.ViewModels;

namespace CarRental.BackOffice.Views;

public partial class LoginView : Window
{
    public LoginView(LoginViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        
        viewModel.OnLoginSuccess += () =>
        {
            this.Close();
        };

        // Fix for PasswordBox binding issue
        txtPassword.PasswordChanged += (s, e) => 
        {
            if (DataContext is LoginViewModel vm)
            {
                vm.Password = txtPassword.Password;
            }
        };
    }
}
