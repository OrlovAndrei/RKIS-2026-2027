public class Profile
{
    public string FirstName { get; init; } = "";
    public string LastName { get; init; } = "";
    public int BirthYear { get; init; }

    public string GetInfo() => $"{FirstName} {LastName}, возраст {DateTime.Now.Year - BirthYear}";
}
