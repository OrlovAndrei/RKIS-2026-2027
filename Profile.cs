using System;

namespace TodoListApp;

public sealed class Profile
{
    public string FirstName { get; }
    public string LastName { get; }
    public int BirthYear { get; }
    public int Age => DateTime.Now.Year - BirthYear;

    public Profile(string firstName, string lastName, int birthYear)
    {
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Введите имя и фамилию.");
        if (birthYear < 1 || birthYear > DateTime.Now.Year)
            throw new ArgumentOutOfRangeException(nameof(birthYear));

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        BirthYear = birthYear;
    }

    public string GetInfo() => $"{FirstName} {LastName}, возраст {Age}";
}
