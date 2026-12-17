namespace TodoListApp;

public sealed class Profile
{
    public string Id { get; init; }
    public string Login { get; set; }
    public string Password { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int BirthYear { get; set; }
    public Profile() : this(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, 0) { }
    public Profile(string firstName, string lastName, int birthYear) : this(Guid.NewGuid().ToString("N"), string.Empty, string.Empty, firstName, lastName, birthYear) { }
    public Profile(string id, string login, string secret, string firstName, string lastName, int birthYear)
    {
        Id = string.IsNullOrWhiteSpace(id) ? Guid.NewGuid().ToString("N") : id;
        Login = login ?? string.Empty; Password = secret ?? string.Empty; FirstName = firstName ?? string.Empty; LastName = lastName ?? string.Empty; BirthYear = birthYear;
    }
    public string GetInfo() { var age = BirthYear > 0 ? Math.Max(0, DateTime.Now.Year - BirthYear) : 0; return $"{FirstName} {LastName}, возраст {age}".Trim(); }
}
