using System.Globalization;

namespace TodoListApp;

public static class FileManager
{
    public static void EnsureDataDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath))
            Directory.CreateDirectory(dirPath);
    }

    public static void SaveProfiles(IEnumerable<Profile> profiles, string filePath)
    {
        WriteLines(filePath, profiles.Select(profile =>
            $"{profile.Id};{Csv.Escape(profile.Login)};{Csv.Escape(profile.Password)};" +
            $"{Csv.Escape(profile.FirstName)};{Csv.Escape(profile.LastName)};{profile.BirthYear}"));
    }

    public static List<Profile> LoadProfiles(string filePath)
    {
        EnsureFile(filePath);
        var profiles = new List<Profile>();
        var ids = new HashSet<Guid>();
        var logins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string line in File.ReadLines(filePath))
        {
            if (string.IsNullOrWhiteSpace(line) || line == "Id;Login;Password;FirstName;LastName;BirthYear")
                continue;

            List<string> fields = Csv.ReadRow(line);
            if (fields.Count != 6 || !Guid.TryParse(fields[0], out Guid id) || id == Guid.Empty ||
                string.IsNullOrWhiteSpace(fields[1]) || !ids.Add(id) || !logins.Add(fields[1]) ||
                !int.TryParse(fields[5], out int birthYear))
                throw new FormatException($"Некорректная запись профиля в файле {filePath}.");

            profiles.Add(new Profile
            {
                Id = id, Login = fields[1], Password = fields[2],
                FirstName = fields[3], LastName = fields[4], BirthYear = birthYear
            });
        }

        return profiles;
    }

    internal static List<TodoItem> LoadItems(string filePath)
    {
        EnsureFile(filePath);
        var items = new List<TodoItem>();
        foreach (string line in File.ReadLines(filePath))
        {
            if (string.IsNullOrWhiteSpace(line) ||
                line is "Index;Text;Status;LastUpdate" or "Index;Text;IsDone;LastUpdate")
                continue;

            List<string> fields = Csv.ReadRow(line);
            if (fields.Count != 4 || !int.TryParse(fields[0], out int index) || index != items.Count)
                throw new FormatException($"Некорректная запись задачи в файле {filePath}.");

            TodoStatus status;
            if (bool.TryParse(fields[2], out bool wasCompleted))
            {
                status = wasCompleted ? TodoStatus.Completed : TodoStatus.NotStarted;
            }
            else
            {
                status = Enum.Parse<TodoStatus>(fields[2], ignoreCase: true);
                if (!Enum.IsDefined(status))
                    throw new FormatException($"Некорректный статус задачи в файле {filePath}.");
            }

            DateTime lastUpdate = DateTime.Parse(fields[3], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
            items.Add(new TodoItem(fields[1], status, lastUpdate));
        }

        return items;
    }

    public static void SaveTodos(TodoList todos, string filePath)
    {
        var rows = new List<string> { "Index;Text;Status;LastUpdate" };
        int index = 0;
        foreach (TodoItem item in todos)
        {
            rows.Add($"{index};{Csv.Escape(item.Text)};{item.Status.ToString()};{item.LastUpdate:O}");
            index++;
        }

        WriteLines(filePath, rows);
    }

    internal static void EnsureFile(string filePath)
    {
        if (!File.Exists(filePath))
            File.WriteAllText(filePath, "");
    }

    internal static void WriteLines(string filePath, IEnumerable<string> lines)
    {
        string temporaryPath = $"{filePath}.{Guid.NewGuid():N}.tmp";
        try
        {
            File.WriteAllLines(temporaryPath, lines);
            File.Move(temporaryPath, filePath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }
}
