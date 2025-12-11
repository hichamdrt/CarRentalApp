using System.Windows;
using CarRental.BackOffice.ViewModels;

namespace CarRental.BackOffice.Views;

public partial class VehicleEditorView : Window
{
    // Constructor for DI if needed, but typically we set DataContext externally in this simple flow
    public VehicleEditorView()
    {
        InitializeComponent();
    }
}
