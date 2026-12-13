internal static class Syntax
{
    public static (string Command, string Arguments) Split(string input)
    {
        string line = input.Trim();
        int split = line.IndexOfAny([' ', '\t']);
        return split < 0 ? (line, "") : (line[..split], line[(split + 1)..].Trim());
    }

    public static string? Quoted(string input)
    {
        string text = input.Trim();
        return text.Length >= 3 && text[0] == '"' && text[^1] == '"' &&
            !string.IsNullOrWhiteSpace(text[1..^1]) ? text[1..^1] : null;
    }

    public static bool Multiline(string input) => input is "-m" or "--multiline" or "--multi-line";

    public static string? ReadMultiline()
    {
        Console.WriteLine("Вводите строки задачи. Завершите ввод командой !end.");
        var text = new System.Text.StringBuilder();
        bool first = true;
        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line is null)
                return null;
            if (line == "!end")
                break;

            if (!first)
                text.Append('\n');
            text.Append(line);
            first = false;
        }

        return string.IsNullOrWhiteSpace(text.ToString()) ? null : text.ToString();
    }

    public static bool ViewFlags(string input, out bool index, out bool status, out bool date)
    {
        index = status = date = false;
        foreach (string flag in input.Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries))
        {
            string? options = flag switch
            {
                "--index" => "i",
                "--status" => "s",
                "--update-date" => "d",
                "--all" => "a",
                _ when flag.Length > 1 && flag[0] == '-' && flag[1] != '-' => flag[1..],
                _ => null
            };

            if (options is null)
                return false;
            foreach (char option in options)
            {
                switch (option)
                {
                    case 'i': index = true; break;
                    case 's': status = true; break;
                    case 'd': date = true; break;
                    case 'a': index = status = date = true; break;
                    default: return false;
                }
            }
        }

        return true;
    }
    public static bool TryStatus(string input, out TodoStatus status)
    {
        if (Enum.GetNames<TodoStatus>().Contains(input, StringComparer.OrdinalIgnoreCase))
        {
            status = Enum.Parse<TodoStatus>(input, ignoreCase: true);
            return true;
        }

        status = default;
        return false;
    }
}
