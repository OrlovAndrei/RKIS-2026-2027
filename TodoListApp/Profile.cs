using System;

namespace TodoListApp;

/// <summary>
/// Профиль пользователя приложения.
/// </summary>
public class Profile
{
    private readonly string _firstName;
    private readonly string _lastName;
    private readonly int _birthYear;

    public Profile(string firstName, string lastName, int birthYear)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new ArgumentException("Имя не может быть пустым.", nameof(firstName));
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            throw new ArgumentException("Фамилия не может быть пустой.", nameof(lastName));
        }

        _firstName = firstName.Trim();
        _lastName = lastName.Trim();
        _birthYear = birthYear;
    }

    public string FirstName => _firstName;

    public string LastName => _lastName;

    public int BirthYear => _birthYear;

    public string GetInfo()
    {
        int age = DateTime.Now.Year - _birthYear;
        return $"{_firstName} {_lastName}, возраст {age}";
    }
}