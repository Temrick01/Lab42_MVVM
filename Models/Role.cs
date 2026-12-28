using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Lab42_MVVM.Models;

public sealed class Role : INotifyPropertyChanged
{
    private string _nameRole = string.Empty;

    public int Id { get; set; }

    public string NameRole
    {
        get => _nameRole;
        set
        {
            if (_nameRole == value) return;
            _nameRole = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
