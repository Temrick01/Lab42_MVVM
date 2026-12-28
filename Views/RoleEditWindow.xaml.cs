using System.Windows;
using Lab42_MVVM.Models;

namespace Lab42_MVVM.Views;

public partial class RoleEditWindow : Window
{
    public RoleEditWindow(Role role, string title)
    {
        InitializeComponent();
        Title = title;
        DataContext = role;
        RoleNameBox.Focus();
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not Role role || string.IsNullOrWhiteSpace(role.NameRole))
        {
            MessageBox.Show("Введите название должности.", "Проверка данных",
                MessageBoxButton.OK, MessageBoxImage.Information);
            RoleNameBox.Focus();
            return;
        }

        role.NameRole = role.NameRole.Trim();
        DialogResult = true;
    }
}
