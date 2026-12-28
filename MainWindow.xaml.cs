using System.Windows;
using Lab42_MVVM.Data;
using Lab42_MVVM.ViewModels;
using Lab42_MVVM.Views;

namespace Lab42_MVVM;

public partial class MainWindow : Window
{
    private readonly CompanyStore _store = new();

    public MainWindow() => InitializeComponent();

    private void Employees_Click(object sender, RoutedEventArgs e)
    {
        new EmployeeWindow(new PersonViewModel(_store)) { Owner = this }.Show();
    }

    private void Roles_Click(object sender, RoutedEventArgs e)
    {
        new RoleWindow(new RoleViewModel(_store)) { Owner = this }.Show();
    }
}
