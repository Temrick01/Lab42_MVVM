using System.Windows;
using Lab42_MVVM.ViewModels;

namespace Lab42_MVVM.Views;

public partial class RoleWindow : Window
{
    public RoleWindow(RoleViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
