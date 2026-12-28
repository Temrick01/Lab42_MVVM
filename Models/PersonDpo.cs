using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Lab42_MVVM.Models;

// Представление сотрудника для таблицы: хранит и код должности, и ее название.
public sealed class PersonDpo : INotifyPropertyChanged
{
    private string _roleName = string.Empty;
    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private DateTime _birthday;

    public int Id { get; set; }
    public int RoleId { get; set; }

    public string RoleName
    {
        get => _roleName;
        set { if (_roleName == value) return; _roleName = value; OnPropertyChanged(); }
    }

    public string FirstName
    {
        get => _firstName;
        set { if (_firstName == value) return; _firstName = value; OnPropertyChanged(); }
    }

    public string LastName
    {
        get => _lastName;
        set { if (_lastName == value) return; _lastName = value; OnPropertyChanged(); }
    }

    public DateTime Birthday
    {
        get => _birthday;
        set { if (_birthday == value) return; _birthday = value; OnPropertyChanged(); }
    }

    public PersonDpo ShallowCopy() => (PersonDpo)MemberwiseClone();

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
