
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace TodoListApp
{
    public static class FileManager
    {
        public static string TodoFilePath { get; private set; }
        public static string ProfileFilePath { get; private set; }

        public static void EnsureDataDirectory(string dirPath)
        {
            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }

            TodoFilePath = Path.Combine(dirPath, "todo.csv");
            ProfileFilePath = Path.Combine(dirPath, "profile.txt");
        }

        public static void SaveProfile(Profile profile, string filePath)
        {
            if (profile == null)
                return;

            string content =
                profile.FirstName + Environment.NewLine +
                profile.LastName + Environment.NewLine +
                profile.BirthYear.ToString(CultureInfo.InvariantCulture);

            File.WriteAllText(filePath, content, Encoding.UTF8);
        }

        public static Profile LoadProfile(string filePath)
        {
            if (!File.Exists(filePath))
                return null;

            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

            if (lines.Length < 3)
                return null;

            if (!int.TryParse(lines[2], out int birthYear))
                return null;

            return new Profile(lines[0], lines[1], birthYear);
        }

        public static void SaveTodos(TodoList todos, string filePath)
        {
            if (todos == null || string.IsNullOrWhiteSpace(filePath))
                return;

            StringBuilder builder = new StringBuilder();

            builder.AppendLine("Index;Text;Status;LastUpdate");

            int index = 1;

            foreach (TodoItem item in todos.GetItems())
            {
                string text = EscapeText(item.Text);

                builder.Append(index);
                builder.Append(';');
                builder.Append(text);
                builder.Append(';');
                builder.Append(item.Status.ToString());
                builder.Append(';');
                builder.AppendLine(
                    item.LastUpdate.ToString(
                        "O",
                        CultureInfo.InvariantCulture
                    )
                );

                index++;
            }

            File.WriteAllText(filePath, builder.ToString(), Encoding.UTF8);
        }

        public static TodoList LoadTodos(string filePath)
        {
            TodoList todos = new TodoList();

            if (!File.Exists(filePath))
                return todos;

            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;

                try
                {
                    string[] fields = ParseCsvLine(lines[i]);

                    if (fields.Length != 4)
                        continue;

                    string text = RestoreText(fields[1]);

                    if (!Enum.TryParse<TodoStatus>(
                        fields[2],
                        true,
                        out TodoStatus status))
                    {
                        status = TodoStatus.NotStarted;
                    }

                    if (!DateTime.TryParse(
                        fields[3],
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.RoundtripKind,
                        out DateTime lastUpdate))
                    {
                        lastUpdate = DateTime.Now;
                    }

                    TodoItem item = new TodoItem(
                        text,
                        status,
                        lastUpdate
                    );

                    todos.Add(item);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        $"Предупреждение: строка {i + 1} пропущена. {ex.Message}"
                    );
                }
            }

            return todos;
        }

        private static string EscapeText(string text)
        {
            return text
                .Replace("\r\n", "\n")
                .Replace("\r", "\n")
                .Replace("\\", "\\\\")
                .Replace("\n", "\\n")
                .Replace(";", "\\;");
        }

        private static string RestoreText(string text)
        {
            StringBuilder result = new StringBuilder();

            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == '\\' && i + 1 < text.Length)
                {
                    char next = text[i + 1];

                    if (next == 'n')
                    {
                        result.Append('\n');
                        i++;
                    }
                    else if (next == ';')
                    {
                        result.Append(';');
                        i++;
                    }
                    else if (next == '\\')
                    {
                        result.Append('\\');
                        i++;
                    }
                    else
                    {
                        result.Append(text[i]);
                    }
                }
                else
                {
                    result.Append(text[i]);
                }
            }

            return result.ToString();
        }

        private static string[] ParseCsvLine(string line)
        {
            List<string> fields = new List<string>();
            StringBuilder current = new StringBuilder();

            bool escaped = false;

            foreach (char c in line)
            {
                if (escaped)
                {
                    current.Append(c);
                    escaped = false;
                }
                else if (c == '\\')
                {
                    current.Append(c);
                    escaped = true;
                }
                else if (c == ';')
                {
                    fields.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }

            fields.Add(current.ToString());

            return fields.ToArray();
        }
    }
}
