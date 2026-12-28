using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Lab42_MVVM.Data;
using Lab42_MVVM.Helpers;
using Lab42_MVVM.Models;
using Lab42_MVVM.Views;

namespace Lab42_MVVM.ViewModels;

public sealed class RoleViewModel : ViewModelBase
{
    private readonly CompanyStore _store;
    private Role? _selectedRole;
    private RelayCommand? _addRole;
    private RelayCommand? _editRole;
    private RelayCommand? _deleteRole;

    public ObservableCollection<Role> ListRole => _store.Roles;

    public Role? SelectedRole
    {
        get => _selectedRole;
        set
        {
            if (ReferenceEquals(_selectedRole, value)) return;
            _selectedRole = value;
            OnPropertyChanged();
            CommandManager.InvalidateRequerySuggested();
        }
    }

    public RelayCommand AddRole => _addRole ??= new RelayCommand(_ => Add());

    public RelayCommand EditRole => _editRole ??= new RelayCommand(
        _ => Edit(), _ => SelectedRole is not null && ListRole.Count > 0);

    public RelayCommand DeleteRole => _deleteRole ??= new RelayCommand(
        _ => Delete(), _ => SelectedRole is not null && ListRole.Count > 0);

    public RoleViewModel(CompanyStore store) => _store = store;

    private int MaxId() => ListRole.Count == 0 ? 0 : ListRole.Max(r => r.Id);

    private void Add()
    {
        var role = new Role { Id = MaxId() + 1, NameRole = string.Empty };
        var dialog = new RoleEditWindow(role, "Новая должность")
        {
            Owner = Application.Current.MainWindow
        };

        if (dialog.ShowDialog() == true)
        {
            ListRole.Add(role);
            SelectedRole = role;
        }
    }

    private void Edit()
    {
        if (SelectedRole is not { } selected) return;

        // Редактируется копия: отмена диалога не меняет исходный объект.
        var draft = new Role { Id = selected.Id, NameRole = selected.NameRole };
        var dialog = new RoleEditWindow(draft, "Редактирование должности")
        {
            Owner = Application.Current.MainWindow
        };

        if (dialog.ShowDialog() == true)
            selected.NameRole = draft.NameRole;
    }

    private void Delete()
    {
        if (SelectedRole is not { } selected) return;

        bool isUsed = _store.People.Any(p => p.RoleId == selected.Id);
        if (isUsed)
        {
            MessageBox.Show(
                "Нельзя удалить должность, пока она назначена сотрудникам. " +
                "Сначала назначьте этим сотрудникам другую должность.",
                "Удаление невозможно", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var result = MessageBox.Show(
            $"Удалить должность «{selected.NameRole}»?",
            "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);

        if (result == MessageBoxResult.Yes)
        {
            ListRole.Remove(selected);
            SelectedRole = null;
        }
    }
}
