internal sealed class Profile(string firstName, string lastName, int birthYear)
{
    public string FirstName { get; private set; } = firstName;
    public string LastName { get; private set; } = lastName;
    public int BirthYear { get; private set; } = birthYear;

    public string GetInfo() => $"{FirstName} {LastName}, возраст {DateTime.Now.Year - BirthYear}";

    public void UpdateFrom(Profile profile)
    {
        FirstName = profile.FirstName;
        LastName = profile.LastName;
        BirthYear = profile.BirthYear;
    }

    public static Profile? ReadFromConsole()
    {
        Console.Write("Имя: ");
        string firstName = Console.ReadLine()?.Trim() ?? "";
        Console.Write("Фамилия: ");
        string lastName = Console.ReadLine()?.Trim() ?? "";
        if (firstName.Length == 0 || lastName.Length == 0)
        {
            Console.WriteLine("Нужно ввести имя и фамилию.");
            return null;
        }

        Console.Write("Год рождения: ");
        if (!TryParseBirthYear(Console.ReadLine(), out int birthYear))
        {
            Console.WriteLine("Введите корректный год рождения.");
            return null;
        }

        return new Profile(firstName, lastName, birthYear);
    }

    public static bool TryParseBirthYear(string? text, out int year)
    {
        return int.TryParse(text, out year) && year >= 1 && year <= DateTime.Now.Year;
    }
}
