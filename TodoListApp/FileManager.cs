using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace TodoListApp;

/// <summary>
/// Сохранение и загрузка данных приложения через классы File, Directory и Path.
/// </summary>
public static class FileManager
{
    private const char FieldSeparator = ';';

    public static void EnsureDataDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath))
        {
            Directory.CreateDirectory(dirPath);
        }
    }

    /// <summary>
    /// Подписывает сохранение файла на все события изменения списка задач.
    /// </summary>
    public static void AttachTo(TodoList todos, string filePath)
    {
        ArgumentNullException.ThrowIfNull(todos);
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        todos.OnTodoAdded += _ => SaveTodos(todos, filePath);
        todos.OnTodoDeleted += _ => SaveTodos(todos, filePath);
        todos.OnTodoUpdated += _ => SaveTodos(todos, filePath);
        todos.OnStatusChanged += _ => SaveTodos(todos, filePath);
    }

    public static void SaveProfile(Profile profile, string filePath)
    {
        ArgumentNullException.ThrowIfNull(profile);
        SaveProfiles(new[] { profile }, filePath);
    }

    public static Profile LoadProfile(string filePath)
    {
        List<Profile> profiles = LoadProfiles(filePath);

        if (profiles.Count == 0)
        {
            throw new InvalidDataException("Файл профиля пуст или имеет неверный формат.");
        }

        return profiles[0];
    }

    public static void SaveProfiles(IEnumerable<Profile> profiles, string filePath)
    {
        ArgumentNullException.ThrowIfNull(profiles);

        StringBuilder builder = new();

        foreach (Profile profile in profiles)
        {
            builder
                .Append(EscapeCsv(profile.Id.ToString()))
                .Append(FieldSeparator)
                .Append(EscapeCsv(profile.Login))
                .Append(FieldSeparator)
                .Append(EscapeCsv(profile.Password))
                .Append(FieldSeparator)
                .Append(EscapeCsv(profile.FirstName))
                .Append(FieldSeparator)
                .Append(EscapeCsv(profile.LastName))
                .Append(FieldSeparator)
                .Append(profile.BirthYear.ToString(CultureInfo.InvariantCulture))
                .Append('\n');
        }

        File.WriteAllText(filePath, builder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }

    public static List<Profile> LoadProfiles(string filePath)
    {
        List<Profile> profiles = new();

        if (!File.Exists(filePath))
        {
            return profiles;
        }

        string[] lines = File.ReadAllLines(filePath);

        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] fields = ParseCsvLine(line);

            if (fields.Length < 6)
            {
                continue;
            }

            if (!Guid.TryParse(fields[0], out Guid id) ||
                !int.TryParse(fields[5], NumberStyles.Integer, CultureInfo.InvariantCulture, out int birthYear))
            {
                continue;
            }

            string login = UnescapeNewlines(fields[1]);
            string password = UnescapeNewlines(fields[2]);
            string firstName = UnescapeNewlines(fields[3]);
            string lastName = UnescapeNewlines(fields[4]);

            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName))
            {
                continue;
            }

            profiles.Add(new Profile(id, login, password, firstName, lastName, birthYear));
        }

        return profiles;
    }

    public static TodoList LoadTodos(string filePath)
    {
        TodoList todos = new();

        if (!File.Exists(filePath))
        {
            return todos;
        }

        string[] lines = File.ReadAllLines(filePath);

        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] fields = ParseCsvLine(line);

            if (fields.Length < 4)
            {
                continue;
            }

            if (!int.TryParse(fields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
            {
                continue;
            }

            string text = UnescapeNewlines(fields[1]);

            if (string.IsNullOrWhiteSpace(text))
            {
                continue;
            }

            TodoStatus status = ParseStatus(fields[2]);

            DateTime lastUpdate = DateTime.TryParse(
                fields[3],
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind,
                out DateTime parsedDate)
                ? parsedDate
                : DateTime.Now;

            todos.Add(new TodoItem(text, status, lastUpdate));
        }

        return todos;
    }

    public static void SaveTodos(TodoList todos, string filePath)
    {
        ArgumentNullException.ThrowIfNull(todos);

        StringBuilder builder = new();

        for (int i = 0; i < todos.Count; i++)
        {
            TodoItem item = todos.GetItem(i);

            builder
                .Append(i.ToString(CultureInfo.InvariantCulture))
                .Append(FieldSeparator)
                .Append(EscapeCsv(item.Text))
                .Append(FieldSeparator)
                .Append(item.Status.ToString())
                .Append(FieldSeparator)
                .Append(item.LastUpdate.ToString("o", CultureInfo.InvariantCulture))
                .Append('\n');
        }

        File.WriteAllText(filePath, builder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }

    private static TodoStatus ParseStatus(string value)
    {
        // Поддержка файлов старого формата, где хранилось true/false.
        if (bool.TryParse(value, out bool legacyIsDone))
        {
            return legacyIsDone ? TodoStatus.Completed : TodoStatus.NotStarted;
        }

        return Enum.TryParse(value, ignoreCase: true, out TodoStatus status)
            ? status
            : TodoStatus.NotStarted;
    }

    private static string EscapeCsv(string text)
    {
        string normalized = text.Replace("\r\n", "\n").Replace('\r', '\n');
        return "\"" + normalized.Replace("\"", "\"\"").Replace("\n", "\\n") + "\"";
    }

    private static string UnescapeNewlines(string text)
    {
        return text.Replace("\\n", "\n");
    }

    private static string[] ParseCsvLine(string line)
    {
        List<string> fields = new();
        StringBuilder current = new();
        bool inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char symbol = line[i];

            if (inQuotes)
            {
                if (symbol == '"')
                {
                    if (i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    current.Append(symbol);
                }
            }
            else if (symbol == '"')
            {
                inQuotes = true;
            }
            else if (symbol == FieldSeparator)
            {
                fields.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(symbol);
            }
        }

        fields.Add(current.ToString());

        return fields.ToArray();
    }
}