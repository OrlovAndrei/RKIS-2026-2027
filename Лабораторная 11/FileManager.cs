using System.Globalization;
using System.Text;
using TodoListApp.Models;

namespace TodoListApp.Services;

public static class FileManager
{
    public static string DataDirectory { get; } =
        Path.Combine(AppContext.BaseDirectory, "data");

    public static string ProfilesPath { get; } =
        Path.Combine(DataDirectory, "profile.csv");

    public static void Initialize()
    {
        Directory.CreateDirectory(DataDirectory);
        if (!File.Exists(ProfilesPath))
            File.WriteAllText(ProfilesPath,
                "Id;Login;Password;FirstName;LastName;BirthYear" + Environment.NewLine,
                new UTF8Encoding(false));
    }

    public static List<Profile> LoadProfiles()
    {
        Initialize();
        var profiles = new List<Profile>();

        foreach (string line in File.ReadLines(ProfilesPath, Encoding.UTF8).Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] fields = ParseCsvLine(line).Select(UnescapeCsv).ToArray();
            if (fields.Length != 6 ||
                !Guid.TryParse(fields[0], out Guid id) ||
                !int.TryParse(fields[5], out int birthYear))
                continue;

            profiles.Add(new Profile(id, fields[1], fields[2], fields[3], fields[4], birthYear));
        }

        return profiles;
    }

    public static void SaveProfiles(IEnumerable<Profile> profiles)
    {
        Initialize();
        var lines = new List<string>
        {
            "Id;Login;Password;FirstName;LastName;BirthYear"
        };

        lines.AddRange(profiles.Select(profile => string.Join(";",
            EscapeCsv(profile.Id.ToString()),
            EscapeCsv(profile.Login),
            EscapeCsv(profile.Password),
            EscapeCsv(profile.FirstName),
            EscapeCsv(profile.LastName),
            EscapeCsv(profile.BirthYear.ToString(CultureInfo.InvariantCulture)))));

        File.WriteAllLines(ProfilesPath, lines, new UTF8Encoding(false));
    }

    public static string GetTodosPath(Guid profileId) =>
        Path.Combine(DataDirectory, $"todos_{profileId}.csv");

    public static TodoList LoadTodos(string filePath)
    {
        var todos = new TodoList();
        if (!File.Exists(filePath))
        {
            SaveTodos(todos, filePath);
            return todos;
        }

        foreach (string line in File.ReadLines(filePath, Encoding.UTF8).Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] fields = ParseCsvLine(line);
            if (fields.Length != 4) continue;

            if (!Enum.TryParse(fields[2], true, out TodoStatus status))
                status = TodoStatus.NotStarted;

            if (!DateTime.TryParse(fields[3], CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind, out DateTime lastUpdate))
                lastUpdate = DateTime.Now;

            todos.Add(new TodoItem(UnescapeCsv(fields[1]), status, lastUpdate));
        }

        return todos;
    }

    public static void SaveTodos(TodoList todos, string filePath)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
        var lines = new List<string> { "Index;Text;Status;LastUpdate" };

        int index = 0;
        foreach (TodoItem item in todos)
        {
            lines.Add(string.Join(";",
                index.ToString(CultureInfo.InvariantCulture),
                EscapeCsv(item.Text),
                item.Status.ToString(),
                item.LastUpdate.ToString("O", CultureInfo.InvariantCulture)));
            index++;
        }

        File.WriteAllLines(filePath, lines, new UTF8Encoding(false));
    }

    public static void SubscribeToTodoList(TodoList todos)
    {
        todos.OnTodoAdded += SaveTodoList;
        todos.OnTodoDeleted += SaveTodoList;
        todos.OnTodoUpdated += SaveTodoList;
        todos.OnStatusChanged += SaveTodoList;
    }

    public static void SaveTodoList(TodoItem changedItem)
    {
        if (AppInfo.CurrentProfileId is Guid profileId &&
            AppInfo.TodosByProfile.TryGetValue(profileId, out TodoList? todos))
        {
            SaveTodos(todos, GetTodosPath(profileId));
        }
    }

    private static string EscapeCsv(string value)
    {
        string escaped = value
            .Replace("\\", "\\\\")
            .Replace("\r", "\\r")
            .Replace("\n", "\\n")
            .Replace("\"", "\"\"");
        return "\"" + escaped + "\"";
    }

    private static string UnescapeCsv(string value)
    {
        var result = new StringBuilder();
        for (int i = 0; i < value.Length; i++)
        {
            if (value[i] == '\\' && i + 1 < value.Length)
            {
                char next = value[++i];
                result.Append(next switch
                {
                    'n' => '\n',
                    'r' => '\r',
                    '\\' => '\\',
                    _ => next
                });
            }
            else
            {
                result.Append(value[i]);
            }
        }

        return result.ToString();
    }

    private static string[] ParseCsvLine(string line)
    {
        var fields = new List<string>();
        var current = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char character = line[i];

            if (character == '"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    current.Append('"');
                    i++;
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (character == ';' && !inQuotes)
            {
                fields.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(character);
            }
        }

        fields.Add(current.ToString());
        return fields.ToArray();
    }
}
