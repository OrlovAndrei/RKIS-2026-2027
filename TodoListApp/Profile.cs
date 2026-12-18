internal sealed class Profile
{
    public string FirstName { get; private set; } = "";
    public string LastName { get; private set; } = "";
    public int BirthYear { get; private set; }
    public bool HasData => BirthYear > 0;

    public Profile()
    {
    }

    public Profile(string firstName, string lastName, int birthYear)
    {
        SetInfo(firstName, lastName, birthYear);
    }

    public void SetInfo(string firstName, string lastName, int birthYear)
    {
        FirstName = firstName;
        LastName = lastName;
        BirthYear = birthYear;
    }

    public string GetInfo() => $"{FirstName} {LastName}, возраст {DateTime.Now.Year - BirthYear}";
}
