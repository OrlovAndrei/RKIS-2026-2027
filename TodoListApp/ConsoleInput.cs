static class ConsoleInput
{
    public static string Required(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = (Console.ReadLine() ?? throw new EndOfStreamException()).Trim();
            if (value.Length > 0) return value;
            Console.WriteLine("Поле обязательно.");
        }
    }

    public static int BirthYear()
    {
        while (true)
        {
            string value = Required("Год рождения: ");
            if (int.TryParse(value, out int year) && year > 0 && year <= DateTime.Today.Year)
                return year;
            Console.WriteLine("Некорректный год рождения.");
        }
    }

    public static string TaskText(string value)
    {
        if (value is "-m" or "--multiline" or "--multi-line")
        {
            Console.WriteLine("Введите текст. Завершите ввод строкой !end.");
            var lines = new List<string>();
            while (true)
            {
                Console.Write("> ");
                string line = Console.ReadLine() ?? throw new EndOfStreamException();
                if (line == "!end") return string.Join('\n', lines);
                lines.Add(line);
            }
        }
        return value.Length >= 2 && value.StartsWith('"') && value.EndsWith('"')
            ? value[1..^1] : value;
    }
}
