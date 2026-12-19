namespace TodoListApp.Models;

public sealed class Profile
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public int BirthYear { get; private set; }

    public Profile(string firstName, string lastName, int birthYear)
    {
        FirstName = string.IsNullOrWhiteSpace(firstName) ? throw new ArgumentException("Введите имя.") : firstName.Trim();
        LastName = string.IsNullOrWhiteSpace(lastName) ? throw new ArgumentException("Введите фамилию.") : lastName.Trim();
        if (birthYear < 1900 || birthYear > DateTime.Now.Year) throw new ArgumentOutOfRangeException(nameof(birthYear));
        BirthYear = birthYear;
    }

    public string GetInfo() => $"{FirstName} {LastName}, возраст {DateTime.Now.Year - BirthYear}";
}