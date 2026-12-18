namespace TodoListApp;

internal static class CommandInput
{
    public static string ReadMultiline()
    {
        var lines = new List<string>();
        while (true)
        {
            string line = Read("> ");
            if (line == "!end")
                return string.Join('\n', lines);
            lines.Add(line);
        }
    }

    public static Profile ReadProfile(Guid id, string login, string password)
    {
        string firstName = Read("Имя: ").Trim();
        string lastName = Read("Фамилия: ").Trim();
        string year = Read("Год рождения: ").Trim();

        if (firstName.Length == 0 || lastName.Length == 0)
            throw new FormatException("Имя и фамилия не должны быть пустыми.");
        if (!int.TryParse(year, out int birthYear) || birthYear < 1 || birthYear > DateTime.Now.Year)
            throw new FormatException("Введите корректный год рождения.");

        return new Profile
        {
            Id = id, Login = login, Password = password,
            FirstName = firstName, LastName = lastName, BirthYear = birthYear
        };
    }

    public static string Read(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? throw new EndOfStreamException();
    }
}
