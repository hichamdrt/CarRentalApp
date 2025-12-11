using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CarRental.BackOffice.Services;
using CarRental.Core.Entities;
using System.Collections.ObjectModel;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;

namespace CarRental.BackOffice.ViewModels;

public partial class UserListViewModel : ObservableObject
{
    private readonly IUserService _userService;
    private readonly IServiceProvider _serviceProvider;

    [ObservableProperty]
    private ObservableCollection<User> users;

    [ObservableProperty]
    private User? selectedUser;

    public UserListViewModel(IUserService userService, IServiceProvider serviceProvider)
    {
        _userService = userService;
        _serviceProvider = serviceProvider;
        Users = new ObservableCollection<User>();
        
        LoadUsersAsync();
    }

    public async Task LoadUsersAsync()
    {
        Users.Clear();
        var list = await _userService.GetAllAsync();
        foreach (var item in list)
        {
            Users.Add(item);
        }
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (SelectedUser == null) return;
        
        var result = MessageBox.Show($"Are you sure you want to delete {SelectedUser.FirstName} {SelectedUser.LastName}?", 
            "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            await _userService.DeleteAsync(SelectedUser.Id);
            await LoadUsersAsync();
        }
    }

    [RelayCommand]
    private void Add()
    {
        OpenEditor(null);
    }

    [RelayCommand]
    private void Edit()
    {
        if (SelectedUser == null) return;
        OpenEditor(SelectedUser);
    }

    private void OpenEditor(User? user)
    {
        var vm = new UserViewModel(_userService, user, async () => 
        {
            await LoadUsersAsync();
        });

        var view = _serviceProvider.GetRequiredService<Views.UserEditorView>();
        view.DataContext = vm;
        
        if (view is Window window)
        {
            // Close logic handled by ViewModel calling Close on Window or similar pattern
            // Here we just show dialog.
            // Creating a simple interaction:
             vm.PropertyChanged += (s, e) => { }; // Placeholder
             window.ShowDialog();
        }
    }
}
