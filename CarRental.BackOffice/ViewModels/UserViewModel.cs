using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CarRental.BackOffice.Services;
using CarRental.Core.Entities;
using CarRental.Core.Enums;
using System.Windows;

namespace CarRental.BackOffice.ViewModels;

public partial class UserViewModel : ObservableObject
{
    private readonly IUserService _userService;
    private readonly Action _onSave;

    [ObservableProperty]
    private User user;

    public IEnumerable<UserRole> Roles => Enum.GetValues<UserRole>();

    public UserViewModel(IUserService userService, User? existingUser = null, Action? onSave = null)
    {
        _userService = userService;
        _onSave = onSave ?? (() => {});
        User = existingUser ?? new User();
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (User.Id == 0)
        {
            await _userService.AddAsync(User);
        }
        else
        {
            await _userService.UpdateAsync(User);
        }

        _onSave.Invoke();
    }

    [RelayCommand]
    private void Cancel(Window window)
    {
        window?.Close();
    }
}
