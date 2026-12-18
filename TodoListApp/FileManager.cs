using System.Globalization;
using System.Text;

static class FileManager
{
    public static string DataPath => Path.Combine(AppContext.BaseDirectory, "data");
    public static string ProfilePath => Path.Combine(DataPath, "profile.txt");
    public static string TodoPath => Path.Combine(DataPath, "todo.csv");

    public static void EnsureDataDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath)) Directory.CreateDirectory(dirPath);
    }

    private static void WriteFile(string filePath, string content)
    {
        if (File.Exists(filePath)) File.WriteAllText(filePath, content);
        else
        {
            using StreamWriter writer = File.CreateText(filePath);
            writer.Write(content);
        }
    }

    public static void SaveProfile(Profile profile, string filePath)
    {
        WriteFile(filePath, string.Join(Environment.NewLine,
            profile.FirstName, profile.LastName, profile.BirthYear.ToString(CultureInfo.InvariantCulture)));
    }

    public static Profile LoadProfile(string filePath)
    {
        if (!File.Exists(filePath)) return new Profile();
        string[] lines = File.ReadAllLines(filePath);
        if (lines.Length != 3 || !int.TryParse(lines[2], out int birthYear))
            throw new FormatException("Некорректный файл профиля.");
        return new Profile(lines[0], lines[1], birthYear);
    }

    public static void SaveTodos(TodoList todos, string filePath)
    {
        var lines = new List<string> { "Index;Text;Status;LastUpdate" };
        for (int i = 0; i < todos.Count; i++)
        {
            TodoItem item = todos.GetItem(i);
            string status = item.Status.ToString();
            lines.Add($"{i};{Escape(item.Text)};{status};{item.LastUpdate.ToString("O", CultureInfo.InvariantCulture)}");
        }
        WriteFile(filePath, string.Join(Environment.NewLine, lines));
    }

    public static TodoList LoadTodos(string filePath)
    {
        var todos = new TodoList();
        if (!File.Exists(filePath)) return todos;
        string[] lines = File.ReadAllLines(filePath);
        if (lines.Length == 0) return todos;
        string header = lines[0];
        if (header != "Index;Text;Status;LastUpdate" && header != "Index;Text;IsDone;LastUpdate")
            throw new FormatException("Некорректный заголовок CSV.");
        foreach (string line in lines.Skip(1))
        {
            string[] fields = SplitFields(line);
            if (fields.Length != 4 || !int.TryParse(fields[0], out int index) || index != todos.Count)
                throw new FormatException("Некорректная строка CSV.");
            DateTime date = DateTime.Parse(fields[3], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
            TodoStatus status;
            if (header == "Index;Text;IsDone;LastUpdate")
                status = bool.Parse(fields[2]) ? TodoStatus.Completed : TodoStatus.NotStarted;
            else
                status = Enum.Parse<TodoStatus>(fields[2]);
            if (!Enum.IsDefined(status)) throw new FormatException("Некорректный статус.");
            todos.Add(new TodoItem(Unescape(fields[1]), status, date));
        }
        return todos;
    }

    private static string Escape(string text) => "\"" + text.Replace("\\", "\\\\")
        .Replace("\r", "\\r").Replace("\n", "\\n").Replace("\"", "\"\"") + "\"";

    private static string Unescape(string text)
    {
        var result = new StringBuilder();
        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] != '\\' || i + 1 == text.Length) { result.Append(text[i]); continue; }
            char next = text[++i];
            result.Append(next switch { 'n' => '\n', 'r' => '\r', '\\' => '\\', _ => next });
        }
        return result.ToString();
    }

    private static string[] SplitFields(string line)
    {
        var fields = new List<string>();
        var field = new StringBuilder();
        bool quoted = false;
        for (int i = 0; i < line.Length; i++)
        {
            char ch = line[i];
            if (ch == '"')
            {
                if (quoted && i + 1 < line.Length && line[i + 1] == '"')
                {
                    field.Append('"');
                    i++;
                }
                else quoted = !quoted;
            }
            else if (ch == ';' && !quoted)
            {
                fields.Add(field.ToString());
                field.Clear();
            }
            else field.Append(ch);
        }
        if (quoted) throw new FormatException("Незакрытые кавычки в CSV.");
        fields.Add(field.ToString());
        return fields.ToArray();
    }
}
