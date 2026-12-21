namespace TodoListApp;

public sealed class Profile
{
    public Profile(string firstName, string lastName, int birthYear)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
        ArgumentException.ThrowIfNullOrWhiteSpace(lastName);
        if (birthYear <= 0 || birthYear > DateTime.Now.Year)
            throw new ArgumentOutOfRangeException(nameof(birthYear));

        FirstName = firstName;
        LastName = lastName;
        BirthYear = birthYear;
    }

    public string FirstName { get; }

    public string LastName { get; }

    public int BirthYear { get; }

    public string GetInfo()
    {
        int age = DateTime.Now.Year - BirthYear;
        return $"{FirstName} {LastName}, возраст {age}";
    }
}
