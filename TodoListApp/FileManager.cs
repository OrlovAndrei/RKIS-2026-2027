using System.Text;

namespace TodoListApp
{
    internal static class FileManager
    {
        public static readonly string DataDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
        public static readonly string ProfilePath = Path.Combine(DataDirectory, "profile.txt");
        public static readonly string TodoPath = Path.Combine(DataDirectory, "todo.csv");

        public static void EnsureDataDirectory(string dirPath)
        {
            if (!Directory.Exists(dirPath))
                Directory.CreateDirectory(dirPath);
        }

        public static void SaveProfile(Profile profile, string filePath)
        {
            if (!File.Exists(filePath))
                File.WriteAllText(filePath, "");

            string[] lines = { profile.FirstName, profile.LastName, profile.BirthYear.ToString() };
            File.WriteAllLines(filePath, lines);
        }

        public static Profile? LoadProfile(string filePath)
        {
            if (!File.Exists(filePath))
                return null;

            string[] lines = File.ReadAllLines(filePath);
            if (lines.Length != 3 || string.IsNullOrWhiteSpace(lines[0]) || string.IsNullOrWhiteSpace(lines[1]))
                return null;

            if (!int.TryParse(lines[2], out int year) || year <= 0 || year > DateTime.Now.Year)
                return null;

            return new Profile(lines[0], lines[1], year);
        }

        public static void SaveTodos(TodoList todos, string filePath)
        {
            if (!File.Exists(filePath))
                File.WriteAllText(filePath, "");

            var lines = new List<string>();
            foreach (TodoItem item in todos)
            {
                string done = item.Status == TodoStatus.Completed ? "true" : "false";
                lines.Add($"{lines.Count};{EscapeCsv(item.Text)};{done};{item.LastUpdate:yyyy-MM-ddTHH:mm:ss}");
            }

            File.WriteAllLines(filePath, lines);
        }

        public static TodoList LoadTodos(string filePath)
        {
            var todos = new TodoList();
            if (!File.Exists(filePath))
                return todos;

            foreach (string line in File.ReadAllLines(filePath))
            {
                int start = line.IndexOf('"');
                int end = line.LastIndexOf('"');
                if (start < 2 || end <= start || end + 1 >= line.Length)
                    continue;
                if (line[start - 1] != ';' || line[end + 1] != ';')
                    continue;
                if (!int.TryParse(line[..(start - 1)], out int index) || index < 0)
                    continue;

                string[] fields = line[(end + 2)..].Split(';');
                if (fields.Length != 2 || !bool.TryParse(fields[0], out bool isDone))
                    continue;
                if (!DateTime.TryParse(fields[1], out DateTime lastUpdate))
                    continue;

                string text = UnescapeCsv(line[start..(end + 1)]);
                if (!string.IsNullOrWhiteSpace(text))
                    todos.Add(new TodoItem(text, isDone ? TodoStatus.Completed : TodoStatus.NotStarted, lastUpdate));
            }

            return todos;
        }

        private static string EscapeCsv(string text)
        {
            string escaped = text.Replace("\\", "\\\\").Replace("\"", "\"\"").Replace("\n", "\\n");
            return "\"" + escaped + "\"";
        }

        private static string UnescapeCsv(string field)
        {
            string text = field[1..^1].Replace("\"\"", "\"");
            var result = new StringBuilder();
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == '\\' && i + 1 < text.Length && (text[i + 1] == 'n' || text[i + 1] == '\\'))
                {
                    i++;
                    result.Append(text[i] == 'n' ? '\n' : '\\');
                }
                else
                    result.Append(text[i]);
            }

            return result.ToString();
        }
    }
}
