using System.Windows;
using Lab42_MVVM.Models;

namespace Lab42_MVVM.Views;

public partial class EmployeeEditWindow : Window
{
    public EmployeeEditWindow(PersonDpo person, IEnumerable<Role> roles, string title)
    {
        InitializeComponent();
        Title = title;
        DataContext = person;
        CbRole.ItemsSource = roles;
        CbRole.DisplayMemberPath = nameof(Role.NameRole);
        CbRole.SelectedValuePath = nameof(Role.Id);
        CbRole.SelectedValue = person.RoleId;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not PersonDpo person) return;

        if (string.IsNullOrWhiteSpace(person.LastName) || string.IsNullOrWhiteSpace(person.FirstName))
        {
            MessageBox.Show("Заполните фамилию и имя сотрудника.", "Проверка данных",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (CbRole.SelectedValue is not int roleId)
        {
            MessageBox.Show("Выберите должность сотрудника.", "Проверка данных",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (BirthdayPicker.SelectedDate is null || BirthdayPicker.SelectedDate > DateTime.Today)
        {
            MessageBox.Show("Укажите корректную дату рождения (не позднее сегодняшней даты).",
                "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        person.RoleId = roleId;
        person.FirstName = person.FirstName.Trim();
        person.LastName = person.LastName.Trim();
        person.Birthday = BirthdayPicker.SelectedDate.Value;
        DialogResult = true;
    }
}
