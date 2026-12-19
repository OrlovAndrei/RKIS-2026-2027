namespace TodoListApp.Models;

public sealed record Profile(
    Guid Id,
    string Login,
    string Password,
    string FirstName,
    string LastName,
    int BirthYear)
{
    public string GetInfo() =>
        $"{FirstName} {LastName}, возраст {DateTime.Now.Year - BirthYear}";
}
