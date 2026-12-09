internal sealed class Profile(string firstName, string lastName, int birthYear)
{
    public string FirstName { get; } = firstName;
    public string LastName { get; } = lastName;
    public int BirthYear { get; } = birthYear;

    public string GetInfo() => $"{FirstName} {LastName}, возраст {DateTime.Now.Year - BirthYear}";
}
