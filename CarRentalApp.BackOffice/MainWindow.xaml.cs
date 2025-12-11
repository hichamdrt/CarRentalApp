using System.Windows;
using CarRentalApp.BackOffice.ViewModels;

namespace CarRentalApp.BackOffice;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}