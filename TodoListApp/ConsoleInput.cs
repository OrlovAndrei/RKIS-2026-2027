using System.Text;

internal static class ConsoleInput
{
    internal static bool TryReadProfile(out string firstName, out string lastName, out int birthYear)
    {
        firstName = ReadName("Введите имя: ") ?? "";
        lastName = "";
        birthYear = 0;
        if (firstName.Length == 0)
        {
            return false;
        }

        lastName = ReadName("Введите фамилию: ") ?? "";
        if (lastName.Length == 0)
        {
            return false;
        }

        while (true)
        {
            Console.Write("Введите год рождения: ");
            string? line = Console.ReadLine();
            if (line is null)
            {
                return false;
            }

            if (int.TryParse(line, out birthYear) && birthYear > 0 && birthYear <= DateTime.Now.Year)
            {
                return true;
            }

            Console.WriteLine("Введите корректный год рождения.");
        }
    }

    internal static string? ReadMultiline()
    {
        var text = new StringBuilder();
        bool firstLine = true;
        Console.WriteLine("Введите текст задачи. Для окончания введите !end.");
        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line is null)
            {
                return null;
            }

            if (line == "!end")
            {
                return text.ToString();
            }

            if (!firstLine)
            {
                text.Append('\n');
            }

            text.Append(line);
            firstLine = false;
        }
    }

    private static string? ReadName(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? name = Console.ReadLine();
            if (name is null)
            {
                return null;
            }

            if (!string.IsNullOrWhiteSpace(name))
            {
                return name.Trim();
            }

            Console.WriteLine("Это поле не должно быть пустым.");
        }
    }
}
