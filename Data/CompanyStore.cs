using System.Collections.ObjectModel;
using Lab42_MVVM.Models;

namespace Lab42_MVVM.Data;

// Общий источник данных для двух окон. Данные хранятся в памяти, как в методичке.
public sealed class CompanyStore
{
    public ObservableCollection<Role> Roles { get; } = new()
    {
        new Role { Id = 1, NameRole = "Директор" },
        new Role { Id = 2, NameRole = "Бухгалтер" },
        new Role { Id = 3, NameRole = "Менеджер" }
    };

    public ObservableCollection<Person> People { get; } = new()
    {
        new Person { Id = 1, RoleId = 1, FirstName = "Иван", LastName = "Иванов", Birthday = new DateTime(1980, 2, 28) },
        new Person { Id = 2, RoleId = 2, FirstName = "Петр", LastName = "Петров", Birthday = new DateTime(1981, 3, 20) },
        new Person { Id = 3, RoleId = 3, FirstName = "Виктор", LastName = "Викторов", Birthday = new DateTime(1982, 4, 15) },
        new Person { Id = 4, RoleId = 3, FirstName = "Сидор", LastName = "Сидоров", Birthday = new DateTime(1983, 5, 10) }
    };
}
