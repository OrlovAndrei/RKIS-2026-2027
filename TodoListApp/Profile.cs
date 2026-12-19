class Profile
{
    public Guid Id { get; }
    public string Login { get; }
    public string Password { get; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public int BirthYear { get; private set; }

    public Profile(Guid id, string login, string password, string firstName, string lastName, int birthYear)
    {
        if (id == Guid.Empty || string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
            birthYear < 1 || birthYear > DateTime.Now.Year)
            throw new ArgumentException("Некорректные данные профиля.");
        Id = id;
        Login = login;
        Password = password;
        FirstName = firstName;
        LastName = lastName;
        BirthYear = birthYear;
    }

    public string GetInfo() => $"{FirstName} {LastName}, возраст {DateTime.Now.Year - BirthYear}";
}
