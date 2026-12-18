public sealed class Profile
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public int BirthYear { get; set; }

    public string GetInfo() => $"{FirstName} {LastName}, возраст {DateTime.Now.Year - BirthYear}";
    public Profile Copy() => new() { FirstName = FirstName, LastName = LastName, BirthYear = BirthYear };
}
