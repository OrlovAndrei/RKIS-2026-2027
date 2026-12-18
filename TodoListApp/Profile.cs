class Profile
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public int BirthYear { get; private set; }

    public Profile() : this("", "", 0) { }

    public Profile(string firstName, string lastName, int birthYear)
    {
        FirstName = firstName;
        LastName = lastName;
        BirthYear = birthYear;
    }

    public void Set(string firstName, string lastName, int birthYear)
    {
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
            birthYear < 1 || birthYear > DateTime.Now.Year)
            throw new ArgumentException("Некорректные данные профиля.");
        FirstName = firstName;
        LastName = lastName;
        BirthYear = birthYear;
    }

    public string GetInfo() => BirthYear == 0 ? "Профиль не заполнен." :
        $"{FirstName} {LastName}, возраст {DateTime.Now.Year - BirthYear}";

    public Profile Copy() => new Profile(FirstName, LastName, BirthYear);

    public void CopyFrom(Profile profile)
    {
        FirstName = profile.FirstName;
        LastName = profile.LastName;
        BirthYear = profile.BirthYear;
    }
}
