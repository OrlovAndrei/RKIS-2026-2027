namespace TodoList;
internal sealed class Profile
{
    public Guid Id { get; set; }
    public string Login { get; set; } = "";
    // В CSV хранится производный ключ с солью, а не пароль в открытом виде.
    public string Password { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public int BirthYear { get; set; }
    public string GetInfo() => $"{FirstName} {LastName}, возраст: {DateTime.Now.Year - BirthYear}, год рождения: {BirthYear}, логин: {Login}";
}
