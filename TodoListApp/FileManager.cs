using System.Globalization;
using System.Text.RegularExpressions;

public static class FileManager
{
    public static readonly string Data = Path.Combine(Environment.CurrentDirectory, "data");
    public static readonly string ProfilePath = Path.Combine(Data, "profile.txt");
    public static readonly string TodoPath = Path.Combine(Data, "todo.csv");

    public static void EnsureDataDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath)) Directory.CreateDirectory(dirPath);
    }

    public static void SaveProfile(Profile profile, string filePath)
    {
        WriteLines(filePath, [profile.FirstName, profile.LastName, profile.BirthYear.ToString()]);
    }

    public static Profile LoadProfile(string filePath)
    {
        if (!File.Exists(filePath)) throw new FileNotFoundException("Профиль не найден.", filePath);
        string[] fields = File.ReadAllLines(filePath);
        if (fields.Length != 3 || !int.TryParse(fields[2], out int year))
            throw new InvalidDataException("Проверьте профиль.");
        return new Profile { FirstName = fields[0], LastName = fields[1], BirthYear = year };
    }

    public static void SaveTodos(TodoList todos, string filePath)
    {
        var lines = new List<string> { "Index;Text;Status;LastUpdate" };
        int i = 0;
        foreach (TodoItem item in todos)
        {
            string text = item.Text.Replace("\\", "\\\\").Replace("\n", "\\n").Replace("\"", "\"\"");
            lines.Add($"{i++};\"{text}\";{item.Status.ToString()};{item.LastUpdate:O}");
        }
        WriteLines(filePath, lines.ToArray());
    }

    private static void WriteLines(string filePath, string[] lines)
    {
        if (!File.Exists(filePath))
        {
            File.WriteAllLines(filePath, lines);
            return;
        }

        string tempPath = filePath + ".tmp";
        File.WriteAllLines(tempPath, lines);
        File.Move(tempPath, filePath, true);
    }

    public static TodoList LoadTodos(string filePath)
    {
        var todos = new TodoList();
        if (!File.Exists(filePath)) return todos;
        foreach (string line in File.ReadLines(filePath).Skip(1))
        {
            // Текст может содержать разделители, поэтому берём два последних поля справа.
            int start = line.IndexOf(';');
            int end = line.LastIndexOf(';');
            int status = end > 0 ? line.LastIndexOf(';', end - 1) : -1;
            if (start < 0 || status <= start ||
                !DateTime.TryParse(line[(end + 1)..], CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind, out DateTime updated))
                throw new InvalidDataException("Ошибка в файле задач.");

            string value = line[(status + 1)..end];
            // В задании 8 статус хранился как true или false.
            if (bool.TryParse(value, out bool completed))
                value = completed ? nameof(TodoStatus.Completed) : nameof(TodoStatus.NotStarted);
            if (!Enum.GetNames<TodoStatus>().Contains(value, StringComparer.OrdinalIgnoreCase))
                throw new InvalidDataException("Неизвестный статус задачи.");
            TodoStatus state = Enum.Parse<TodoStatus>(value, true);

            string text = line[(start + 1)..status];
            if (text.Length >= 2 && text.StartsWith('"') && text.EndsWith('"'))
                text = text[1..^1].Replace("\"\"", "\"");
            text = Regex.Replace(text, @"\\[\\n]", m => m.Value == "\\n" ? "\n" : "\\");
            todos.AddLoaded(new TodoItem(text, state, updated));
        }
        return todos;
    }
}
