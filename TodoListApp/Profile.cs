namespace TodoListApp;

public sealed class Profile
{
    public Guid Id { get; init; }
    public string Login { get; init; } = "";
    public string Password { get; init; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public int BirthYear { get; set; }

    public string GetInfo() => $"{FirstName} {LastName}, возраст {DateTime.Now.Year - BirthYear}";
}
