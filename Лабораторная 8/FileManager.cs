using System.Text;
using TodoListApp.Models;

namespace TodoListApp.Services;

public static class FileManager
{
    public static void EnsureDataDirectory(string dirPath) => Directory.CreateDirectory(dirPath);

    public static void SaveProfile(Profile profile, string filePath)
    {
        PrepareFile(filePath);
        string[] lines = { profile.FirstName, profile.LastName, profile.BirthYear.ToString() };
        File.WriteAllLines(filePath, lines, Encoding.UTF8);
    }

    public static Profile LoadProfile(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Файл профиля не найден.", filePath);
        string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
        if (lines.Length < 3 || !int.TryParse(lines[2], out int birthYear))
            throw new InvalidDataException("Файл профиля имеет неверный формат.");
        return new Profile(lines[0], lines[1], birthYear);
    }

    public static void SaveTodos(TodoList todos, string filePath)
    {
        PrepareFile(filePath);
        var lines = new List<string> { "Index;Text;Status;LastUpdate" };
        int index = 0;
        foreach (TodoItem item in todos)
        {
            lines.Add($"{index};{EscapeCsv(item.Text)};{item.Status};{item.LastUpdate:O}");
            index++;
        }
        File.WriteAllLines(filePath, lines, new UTF8Encoding(false));
    }

    public static TodoList LoadTodos(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Файл задач не найден.", filePath);
        var todos = new TodoList();
        string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
        foreach (string line in lines.Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] parts = SplitCsvLine(line);
            if (parts.Length != 4) continue;
            if (!Enum.TryParse(parts[2], true, out TodoStatus status)) status = TodoStatus.NotStarted;
            if (!DateTime.TryParse(parts[3], null, System.Globalization.DateTimeStyles.RoundtripKind, out DateTime date))
                date = DateTime.Now;
            todos.Add(new TodoItem(UnescapeCsv(parts[1]), status, date));
        }
        return todos;
    }

    private static void PrepareFile(string filePath)
    {
        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);
        if (!File.Exists(filePath))
        {
            using FileStream stream = File.Create(filePath);
        }
    }

    private static string EscapeCsv(string text) =>
        "\"" + text.Replace("\"", "\"\"").Replace("\n", "\\n") + "\"";

    private static string UnescapeCsv(string text) =>
        text.Trim('\"').Replace("\"\"", "\"").Replace("\\n", "\n");

    private static string[] SplitCsvLine(string line)
    {
        var parts = new List<string>();
        var current = new StringBuilder();
        bool inQuotes = false;
        for (int i = 0; i < line.Length; i++)
        {
            char character = line[i];
            if (character == '\"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '\"')
                {
                    current.Append("\"\"");
                    i++;
                }
                else inQuotes = !inQuotes;
            }
            else if (character == ';' && !inQuotes)
            {
                parts.Add(current.ToString());
                current.Clear();
            }
            else current.Append(character);
        }
        parts.Add(current.ToString());
        return parts.ToArray();
    }
}
