internal sealed class Profile(Guid id, string login, string password, string firstName, string lastName, int birthYear)
{
    public Guid Id { get; } = id;
    public string Login { get; } = login;
    public string Password { get; } = password;
    public string FirstName { get; } = firstName;
    public string LastName { get; } = lastName;
    public int BirthYear { get; } = birthYear;

    public string GetInfo() => $"{FirstName} {LastName}, возраст {DateTime.Now.Year - BirthYear}";
}
