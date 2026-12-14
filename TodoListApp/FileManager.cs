
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace TodoListApp
{
    public static class FileManager
    {
        public static string DataDirectory =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");

        public static string ProfileFilePath =>
            Path.Combine(DataDirectory, "profile.csv");

        public static string TodosFilePath =>
            Path.Combine(DataDirectory, "todo.csv");

        public static string GetTodosFilePath(Guid profileId)
        {
            return Path.Combine(DataDirectory, "todos_" + profileId + ".csv");
        }

        public static void EnsureDataDirectory(string dirPath)
        {
            if (string.IsNullOrWhiteSpace(dirPath))
                return;

            if (!Directory.Exists(dirPath))
                Directory.CreateDirectory(dirPath);
        }

        public static void SaveProfiles(List<Profile> profiles, string filePath)
        {
            if (profiles == null || string.IsNullOrWhiteSpace(filePath))
                return;

            EnsureDataDirectory(DataDirectory);

            List<string> lines = new List<string>();

            foreach (Profile profile in profiles)
            {
                lines.Add(string.Join(";",
                    profile.Id,
                    EscapeCsv(profile.Login),
                    EscapeCsv(profile.Password),
                    EscapeCsv(profile.FirstName),
                    EscapeCsv(profile.LastName),
                    profile.BirthYear.ToString(CultureInfo.InvariantCulture)
                ));
            }

            File.WriteAllLines(filePath, lines);
        }

        public static List<Profile> LoadProfiles(string filePath)
        {
            List<Profile> profiles = new List<Profile>();

            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                return profiles;

            foreach (string line in File.ReadAllLines(filePath))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = SplitCsvLine(line);

                if (parts.Length < 6 ||
                    !Guid.TryParse(parts[0], out Guid id))
                    continue;

                int birthYear = int.TryParse(parts[5], out int year)
                    ? year : 2000;

                Profile profile = new Profile(
                    UnescapeCsv(parts[3]),
                    UnescapeCsv(parts[4]),
                    birthYear,
                    UnescapeCsv(parts[1]),
                    UnescapeCsv(parts[2])
                );

                profile.Id = id;
                profiles.Add(profile);
            }

            return profiles;
        }

        public static void SaveProfile(Profile profile, string filePath)
        {
            if (profile == null)
                return;

            SaveProfiles(new List<Profile> { profile }, filePath);
        }

        public static Profile LoadProfile(string filePath)
        {
            List<Profile> profiles = LoadProfiles(filePath);
            return profiles.Count > 0 ? profiles[0] : null!;
        }

        public static void SaveTodos(TodoList todos, string filePath)
        {
            if (todos == null || string.IsNullOrWhiteSpace(filePath))
                return;

            string dir = Path.GetDirectoryName(filePath);

            if (!string.IsNullOrEmpty(dir))
                EnsureDataDirectory(dir);

            List<string> lines = new List<string>();
            int index = 0;

            foreach (TodoItem item in todos)
            {
                string text = EscapeCsv(item.Text ?? "");
                string status = item.Status.ToString();

                string lastUpdate = item.LastUpdate.ToString(
                    "yyyy-MM-ddTHH:mm:ss",
                    CultureInfo.InvariantCulture
                );

                lines.Add($"{index}; {text}; {status}; {lastUpdate}");
                index++;
            }

            File.WriteAllLines(filePath, lines);
        }

        // Обработчик событий TodoList
        public static void SaveTodoList(TodoItem item)
        {
            SaveTodos(
                AppInfo.Todos,
                GetTodosFilePath(AppInfo.CurrentProfileId)
            );
        }

        public static TodoList LoadTodos(string filePath)
        {
            TodoList list = new TodoList();

            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                return list;

            foreach (string rawLine in File.ReadAllLines(filePath))
            {
                if (string.IsNullOrWhiteSpace(rawLine))
                    continue;

                string[] parts = SplitCsvLine(rawLine);

                if (parts.Length < 3)
                    continue;

                string text = UnescapeCsv(parts[1].Trim());
                TodoItem item = new TodoItem(text);

                string statusText = parts[2].Trim();

                if (Enum.TryParse<TodoStatus>(
                    statusText, true, out TodoStatus status
                ) && Enum.IsDefined(typeof(TodoStatus), status))
                {
                    item.Status = status;
                }
                else if (bool.TryParse(statusText, out bool isDone))
                {
                    item.Status = isDone
                        ? TodoStatus.Completed
                        : TodoStatus.NotStarted;
                }
                else
                {
                    item.Status = TodoStatus.NotStarted;
                }

                if (parts.Length >= 4 &&
                    DateTime.TryParse(
                        parts[3].Trim(),
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime lastUpdate))
                {
                    item.LastUpdate = lastUpdate;
                }

                list.Add(item);
            }

            return list;
        }

        private static string EscapeCsv(string text)
        {
            return "\"" +
                (text ?? "").Replace("\"", "\"\"")
                    .Replace("\n", "\\n")
                    .Replace("\r", "") +
                "\"";
        }

        private static string UnescapeCsv(string text)
        {
            string trimmed = text.Trim();

            if (trimmed.Length >= 2 &&
                trimmed.StartsWith("\"") &&
                trimmed.EndsWith("\""))
            {
                trimmed = trimmed.Substring(1, trimmed.Length - 2);
            }

            return trimmed
                .Replace("\\n", "\n")
                .Replace("\"\"", "\"");
        }

        private static string[] SplitCsvLine(string line)
        {
            List<string> fields = new List<string>();
            bool inQuotes = false;
            int start = 0;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    if (inQuotes &&
                        i + 1 < line.Length &&
                        line[i + 1] == '"')
                    {
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ';' && !inQuotes)
                {
                    fields.Add(line.Substring(start, i - start));
                    start = i + 1;
                }
            }

            fields.Add(line.Substring(start));
            return fields.ToArray();
        }
    }
}
