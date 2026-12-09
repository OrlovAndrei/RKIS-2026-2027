internal sealed class TodoConsole(string firstName, string lastName, int birthYear)
{
    private readonly TaskArrays tasks = new();

    public void Run()
    {
        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();
            if (input is null)
                return;

            string[] parts = input.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
                continue;

            string args = parts.Length == 2 ? parts[1] : "";
            switch (parts[0].ToLowerInvariant())
            {
                case "help": Help(); break;
                case "profile": ShowProfile(); break;
                case "view": View(); break;
                case "add": Add(args); break;
                case "done": Done(args); break;
                case "delete": Delete(args); break;
                case "update": Update(args); break;
                case "exit": return;
                default: Console.WriteLine("Неизвестная команда. Введите help."); break;
            }
        }
    }

    private static void Help()
    {
        Console.WriteLine("help, profile, view, exit");
        Console.WriteLine("add \"текст\", done <индекс>, delete <индекс>, update <индекс> \"текст\"");
    }

    private void ShowProfile() => Console.WriteLine($"{firstName} {lastName}, {birthYear}");

    private void Add(string argument)
    {
        string? text = ParseText(argument);
        if (text is null)
            Console.WriteLine("Формат: add \"текст задачи\"");
        else
            tasks.Add(text);
    }

    private void View()
    {
        for (int index = 0; index < tasks.Count; index++)
        {
            var task = tasks.Get(index);
            Console.WriteLine($"{index} {task.Text} {(task.IsDone ? "сделано" : "не сделано")} {task.Date:dd.MM.yyyy HH:mm:ss}");
        }
    }

    private void Done(string argument)
    {
        if (TryIndex(argument, out int index))
            tasks.MarkDone(index);
    }

    private void Delete(string argument)
    {
        if (TryIndex(argument, out int index))
            tasks.Delete(index);
    }

    private void Update(string arguments)
    {
        string[] parts = arguments.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        string? text = parts.Length == 2 ? ParseText(parts[1]) : null;
        if (text is null)
            Console.WriteLine("Формат: update <индекс> \"новый текст\"");
        else if (TryIndex(parts[0], out int index))
            tasks.Update(index, text);
    }

    private bool TryIndex(string input, out int index)
    {
        if (int.TryParse(input, out index) && index >= 0 && index < tasks.Count)
            return true;
        Console.WriteLine("Индекс задачи вне списка.");
        return false;
    }

    private static string? ParseText(string input)
    {
        string text = input.Trim();
        return text.Length >= 3 && text[0] == '"' && text[^1] == '"' &&
            !string.IsNullOrWhiteSpace(text[1..^1]) ? text[1..^1] : null;
    }
}
