using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using Lab42_MVVM.Data;
using Lab42_MVVM.Helpers;
using Lab42_MVVM.Models;
using Lab42_MVVM.Views;

namespace Lab42_MVVM.ViewModels;

public sealed class PersonViewModel : ViewModelBase
{
    private readonly CompanyStore _store;
    private PersonDpo? _selectedPersonDpo;
    private RelayCommand? _addPerson;
    private RelayCommand? _editPerson;
    private RelayCommand? _deletePerson;

    public ObservableCollection<PersonDpo> ListPersonDpo { get; } = new();
    public ObservableCollection<Role> ListRole => _store.Roles;

    public PersonDpo? SelectedPersonDpo
    {
        get => _selectedPersonDpo;
        set
        {
            if (ReferenceEquals(_selectedPersonDpo, value)) return;
            _selectedPersonDpo = value;
            OnPropertyChanged();
            CommandManager.InvalidateRequerySuggested();
        }
    }

    public RelayCommand AddPerson => _addPerson ??= new RelayCommand(_ => Add());

    public RelayCommand EditPerson => _editPerson ??= new RelayCommand(
        _ => Edit(), _ => SelectedPersonDpo is not null && ListPersonDpo.Count > 0);

    public RelayCommand DeletePerson => _deletePerson ??= new RelayCommand(
        _ => Delete(), _ => SelectedPersonDpo is not null && ListPersonDpo.Count > 0);

    public PersonViewModel(CompanyStore store)
    {
        _store = store;

        foreach (var role in _store.Roles)
            role.PropertyChanged += Role_PropertyChanged;
        _store.Roles.CollectionChanged += Roles_CollectionChanged;

        foreach (var person in _store.People)
            ListPersonDpo.Add(ToDpo(person));
    }

    private void Roles_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems is not null)
        {
            foreach (Role role in e.NewItems)
                role.PropertyChanged += Role_PropertyChanged;
        }
        if (e.OldItems is not null)
        {
            foreach (Role role in e.OldItems)
                role.PropertyChanged -= Role_PropertyChanged;
        }
    }

    private void Role_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is not Role role || e.PropertyName != nameof(Role.NameRole)) return;
        foreach (var person in ListPersonDpo.Where(p => p.RoleId == role.Id))
            person.RoleName = role.NameRole;
    }

    private PersonDpo ToDpo(Person person)
    {
        var roleName = _store.Roles.FirstOrDefault(r => r.Id == person.RoleId)?.NameRole
                       ?? "Не назначена";
        return new PersonDpo
        {
            Id = person.Id,
            RoleId = person.RoleId,
            RoleName = roleName,
            FirstName = person.FirstName,
            LastName = person.LastName,
            Birthday = person.Birthday
        };
    }

    private Person ToPerson(PersonDpo person) => new()
    {
        Id = person.Id,
        RoleId = person.RoleId,
        FirstName = person.FirstName,
        LastName = person.LastName,
        Birthday = person.Birthday
    };

    private int MaxId() => _store.People.Count == 0 ? 0 : _store.People.Max(p => p.Id);

    private void Add()
    {
        if (_store.Roles.Count == 0)
        {
            MessageBox.Show("Сначала добавьте хотя бы одну должность.", "Нет должностей",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var draft = new PersonDpo
        {
            Id = MaxId() + 1,
            RoleId = _store.Roles[0].Id,
            Birthday = DateTime.Today
        };
        var dialog = new EmployeeEditWindow(draft, ListRole, "Новый сотрудник")
        {
            Owner = Application.Current.MainWindow
        };

        if (dialog.ShowDialog() == true)
        {
            draft.RoleName = _store.Roles.First(r => r.Id == draft.RoleId).NameRole;
            _store.People.Add(ToPerson(draft));
            ListPersonDpo.Add(draft);
            SelectedPersonDpo = draft;
        }
    }

    private void Edit()
    {
        if (SelectedPersonDpo is not { } selected) return;

        var draft = selected.ShallowCopy();
        var dialog = new EmployeeEditWindow(draft, ListRole, "Редактирование сотрудника")
        {
            Owner = Application.Current.MainWindow
        };

        if (dialog.ShowDialog() != true) return;

        var role = _store.Roles.FirstOrDefault(r => r.Id == draft.RoleId);
        if (role is null) return;

        selected.RoleId = draft.RoleId;
        selected.RoleName = role.NameRole;
        selected.FirstName = draft.FirstName;
        selected.LastName = draft.LastName;
        selected.Birthday = draft.Birthday;

        var model = _store.People.FirstOrDefault(p => p.Id == selected.Id);
        if (model is not null)
        {
            model.RoleId = selected.RoleId;
            model.FirstName = selected.FirstName;
            model.LastName = selected.LastName;
            model.Birthday = selected.Birthday;
        }
    }

    private void Delete()
    {
        if (SelectedPersonDpo is not { } selected) return;

        var result = MessageBox.Show(
            $"Удалить данные по сотруднику:\n{selected.LastName} {selected.FirstName}?",
            "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes) return;

        ListPersonDpo.Remove(selected);
        var model = _store.People.FirstOrDefault(p => p.Id == selected.Id);
        if (model is not null) _store.People.Remove(model);
        SelectedPersonDpo = null;
    }
}
