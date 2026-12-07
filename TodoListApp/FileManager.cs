using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace TodoListApp
{
    /// <summary>
    /// Отвечает за сохранение и загрузку данных приложения.
    /// Все пути строятся через <see cref="Path.Combine"/> относительно папки data.
    /// </summary>
    public static class FileManager
    {
        private const string DateFormat = "yyyy-MM-ddTHH:mm:ss";

        public static string DataDirectory { get; set; } =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");

        public static string ProfilesFilePath => Path.Combine(DataDirectory, "profile.csv");

        /// <summary>Путь к файлу задач конкретного пользователя.</summary>
        public static string GetTodosFilePath(Guid profileId)
        {
            return Path.Combine(DataDirectory, $"todos_{profileId}.csv");
        }

        /// <summary>Создаёт папку для файлов данных, если её ещё нет.</summary>
        public static void EnsureDataDirectory(string dirPath)
        {
            if (string.IsNullOrWhiteSpace(dirPath))
            {
                throw new ArgumentException("Путь к папке данных не может быть пустым.", nameof(dirPath));
            }

            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }
        }

        public static void SaveProfiles(List<Profile> profiles, string filePath)
        {
            if (profiles == null)
            {
                return;
            }

            EnsureParentDirectory(filePath);

            StringBuilder builder = new StringBuilder();
            builder.AppendLine("Id;Login;Password;FirstName;LastName;BirthYear");

            foreach (Profile profile in profiles)
            {
                builder
                    .Append(profile.Id.ToString("D")).Append(';')
                    .Append(EscapeCsv(profile.Login)).Append(';')
                    .Append(EscapeCsv(profile.Password)).Append(';')
                    .Append(EscapeCsv(profile.FirstName)).Append(';')
                    .Append(EscapeCsv(profile.LastName)).Append(';')
                    .Append(profile.BirthYear.ToString(CultureInfo.InvariantCulture))
                    .AppendLine();
            }

            File.WriteAllText(filePath, builder.ToString(), new UTF8Encoding(false));
        }

        public static List<Profile> LoadProfiles(string filePath)
        {
            List<Profile> profiles = new List<Profile>();

            if (!File.Exists(filePath))
            {
                return profiles;
            }

            foreach (string line in File.ReadAllLines(filePath, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                List<string> fields = SplitCsvLine(line);
                if (fields.Count < 6)
                {
                    continue;
                }

                // Первая строка файла — заголовок, у неё в первом столбце не Guid.
                if (!Guid.TryParse(fields[0], out Guid id))
                {
                    continue;
                }

                if (!int.TryParse(fields[5], NumberStyles.Integer, CultureInfo.InvariantCulture, out int birthYear))
                {
                    continue;
                }

                profiles.Add(new Profile(id, fields[1], fields[2], fields[3], fields[4], birthYear));
            }

            return profiles;
        }

        public static void SaveTodos(TodoList todos, string filePath)
        {
            if (todos == null)
            {
                return;
            }

            EnsureParentDirectory(filePath);

            StringBuilder builder = new StringBuilder();
            builder.AppendLine("Index;Text;Status;LastUpdate");

            for (int i = 0; i < todos.Count; i++)
            {
                TodoItem item = todos.GetItem(i);
                if (item == null)
                {
                    continue;
                }

                builder
                    .Append(i.ToString(CultureInfo.InvariantCulture)).Append(';')
                    .Append(EscapeCsv(item.Text)).Append(';')
                    .Append(item.Status.ToString()).Append(';')
                    .Append(item.LastUpdate.ToString(DateFormat, CultureInfo.InvariantCulture))
                    .AppendLine();
            }

            File.WriteAllText(filePath, builder.ToString(), new UTF8Encoding(false));
        }

        /// <summary>
        /// Обработчик событий <see cref="TodoList"/>: сохраняет задачи текущего профиля.
        /// TodoList не знает о файлах — он лишь сообщает об изменениях.
        /// </summary>
        public static void SaveTodoList(TodoItem item)
        {
            string filePath = AppInfo.CurrentTodosFilePath;
            if (AppInfo.Todos == null || filePath == null)
            {
                return;
            }

            SaveTodos(AppInfo.Todos, filePath);
        }

        public static TodoList LoadTodos(string filePath)
        {
            TodoList todos = new TodoList();

            if (!File.Exists(filePath))
            {
                return todos;
            }

            foreach (string line in File.ReadAllLines(filePath, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                List<string> fields = SplitCsvLine(line);
                if (fields.Count < 4)
                {
                    continue;
                }

                // Первая строка файла — заголовок, у неё в первом столбце не число.
                if (!int.TryParse(fields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
                {
                    continue;
                }

                TodoStatus status = ParseStatus(fields[2]);
                DateTime lastUpdate = ParseDate(fields[3]);
                todos.Add(new TodoItem(UnescapeCsvText(fields[1]), status, lastUpdate));
            }

            return todos;
        }

        private static void EnsureParentDirectory(string filePath)
        {
            string directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                EnsureDataDirectory(directory);
            }
        }

        private static TodoStatus ParseStatus(string rawValue)
        {
            if (Enum.TryParse(rawValue, true, out TodoStatus status))
            {
                return status;
            }

            // Поддержка файлов предыдущей версии, где вместо статуса хранился bool.
            if (bool.TryParse(rawValue, out bool isDone))
            {
                return isDone ? TodoStatus.Completed : TodoStatus.NotStarted;
            }

            return TodoStatus.NotStarted;
        }

        private static DateTime ParseDate(string rawValue)
        {
            if (DateTime.TryParseExact(
                    rawValue,
                    DateFormat,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime exact))
            {
                return exact;
            }

            if (DateTime.TryParse(
                    rawValue,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime fallback))
            {
                return fallback;
            }

            return DateTime.Now;
        }

        /// <summary>Экранирует значение для CSV: кавычки, разделитель и переносы строк.</summary>
        private static string EscapeCsv(string value)
        {
            value = value ?? string.Empty;
            string normalized = value
                .Replace("\r\n", "\n")
                .Replace('\r', '\n')
                .Replace("\"", "\"\"");

            normalized = normalized.Replace("\n", "\\n");
            return "\"" + normalized + "\"";
        }

        /// <summary>Возвращает исходный текст: служебная последовательность \n снова становится переносом.</summary>
        private static string UnescapeCsvText(string value)
        {
            return (value ?? string.Empty).Replace("\\n", "\n");
        }

        /// <summary>Разбирает строку CSV с разделителем ';' и поддержкой кавычек.</summary>
        private static List<string> SplitCsvLine(string line)
        {
            List<string> fields = new List<string>();
            StringBuilder current = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char symbol = line[i];

                if (symbol == '"')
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
                else if (symbol == ';' && !inQuotes)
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
            return fields;
        }
    }
}