using System;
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
            if (todos == null)
                return;

            StringBuilder csv = new StringBuilder();

            csv.AppendLine("Index;Text;IsDone;LastUpdate");

            for (int i = 0; i < todos.Count; i++)
            {
                TodoItem item = todos.GetItem(i);

                if (item == null)
                    continue;

                string escapedText = EscapeCsv(item.Text);

                string date = item.LastUpdate.ToString(
                    "O",
                    CultureInfo.InvariantCulture
                );

                csv.Append(i);
                csv.Append(';');
                csv.Append(escapedText);
                csv.Append(';');
                csv.Append(item.IsDone.ToString().ToLowerInvariant());
                csv.Append(';');
                csv.AppendLine(date);
            }

            File.WriteAllText(filePath, csv.ToString(), Encoding.UTF8);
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

                    string text = fields[1];
                    bool isDone = bool.Parse(fields[2]);

                    DateTime lastUpdate = DateTime.Parse(
                        fields[3],
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.RoundtripKind
                    );

                    TodoItem item = new TodoItem(
                        text,
                        isDone,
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

        private static string EscapeCsv(string value)
        {
            value = value.Replace("\r\n", "\n").Replace("\r", "\n");
            value = value.Replace("\n", "\\n");

            if (value.Contains("\""))
                value = value.Replace("\"", "\"\"");

            if (value.Contains(";") || value.Contains("\""))
                value = "\"" + value + "\"";

            return value;
        }

        private static string[] ParseCsvLine(string line)
        {
            var fields = new System.Collections.Generic.List<string>();
            var current = new StringBuilder();
            bool insideQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    if (insideQuotes && i + 1 < line.Length &&
                        line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        insideQuotes = !insideQuotes;
                    }
                }
                else if (c == ';' && !insideQuotes)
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

            for (int i = 0; i < fields.Count; i++)
            {
                fields[i] = fields[i].Replace("\\n", "\n");
            }

            return fields.ToArray();
        }
    }
}