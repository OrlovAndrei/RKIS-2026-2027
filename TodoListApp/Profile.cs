using System;

namespace TodoListApp;

/// <summary>
/// Профиль пользователя приложения.
/// </summary>
public class Profile
{
    private readonly string _login;
    private readonly string _password;
    private readonly string _firstName;
    private readonly string _lastName;
    private readonly int _birthYear;

    public Profile(Guid id, string login, string password, string firstName, string lastName, int birthYear)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Идентификатор профиля не может быть пустым.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ArgumentException("Логин не может быть пустым.", nameof(login));
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("Пароль не может быть пустым.", nameof(password));
        }

        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new ArgumentException("Имя не может быть пустым.", nameof(firstName));
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            throw new ArgumentException("Фамилия не может быть пустой.", nameof(lastName));
        }

        Id = id;
        _login = login.Trim();
        _password = password;
        _firstName = firstName.Trim();
        _lastName = lastName.Trim();
        _birthYear = birthYear;
    }

    public Guid Id { get; }

    public string Login => _login;

    public string Password => _password;

    public string FirstName => _firstName;

    public string LastName => _lastName;

    public int BirthYear => _birthYear;

    public string GetInfo()
    {
        int age = DateTime.Now.Year - _birthYear;
        return $"{_firstName} {_lastName}, возраст {age}";
    }
}