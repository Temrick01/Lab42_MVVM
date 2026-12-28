using System.Windows;
using Lab42_MVVM.ViewModels;

namespace Lab42_MVVM.Views;

public partial class EmployeeWindow : Window
{
    public EmployeeWindow(PersonViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
