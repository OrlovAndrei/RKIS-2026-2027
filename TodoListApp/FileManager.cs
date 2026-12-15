using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace TodoListApp
{
    internal static class FileManager
    {
        public static readonly string DataDirectory = "data";
        public static readonly string ProfilePath   = Path.Combine(DataDirectory, "profile.txt");
        public static readonly string TodosPath     = Path.Combine(DataDirectory, "todo.csv");

        public static void EnsureDataDirectory(string dirPath)
        {
            if (!Directory.Exists(dirPath))
                Directory.CreateDirectory(dirPath);
        }

        public static void SaveProfile(Profile profile, string filePath)
        {
            if (profile == null) return;

            var sb = new StringBuilder();
            sb.AppendLine(profile.FirstName);
            sb.AppendLine(profile.LastName);
            sb.AppendLine(profile.BirthYear.ToString());

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public static Profile LoadProfile(string filePath)
        {
            if (!File.Exists(filePath)) return null;

            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            if (lines.Length < 3) return null;
            if (string.IsNullOrWhiteSpace(lines[0]) ||
                string.IsNullOrWhiteSpace(lines[1]) ||
                string.IsNullOrWhiteSpace(lines[2])) return null;

            int birthYear;
            if (!int.TryParse(lines[2], out birthYear)) return null;

            return new Profile(lines[0], lines[1], birthYear);
        }

        public static void SaveTodos(TodoList todos, string filePath)
        {
            if (todos == null) return;
            var sb = new StringBuilder();

            for (int i = 0; i < todos.Count; i++)
            {
                TodoItem item = todos.GetItem(i);
                if (item == null) continue;

                sb.Append(i).Append(';')
                  .Append(EscapeCsv(item.Text)).Append(';')
                  .Append(item.IsDone.ToString()).Append(';')
                  .Append(item.LastUpdate.ToString("yyyy-MM-ddTHH:mm:ss"))
                  .AppendLine();
            }
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public static TodoList LoadTodos(string filePath)
        {
            var todos = new TodoList();
            if (!File.Exists(filePath)) return todos;

            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = SplitCsvLine(line);
                if (parts.Length < 4) continue;

                string text = UnescapeCsv(parts[1]);
                TodoStatus isDone;
                DateTime lastUpd;
                if (!Enum.TryParse<TodoStatus>(parts[2], true, out isDone))
                {
                    continue;
                }
                if (!DateTime.TryParse(parts[3], out lastUpd)) continue;

                TodoItem item = new TodoItem(text);
                item.RestoreState(isDone, lastUpd);

                todos.Add(item);
            }

            return todos;
        }

        private static string EscapeCsv(string text)
        {
            if (text == null) text = "";
            return "\"" + text.Replace("\"", "\"\"").Replace("\n", "\\n") + "\"";
        }

        private static string UnescapeCsv(string text)
        {
            if (text == null) return "";
            return text.Trim('"').Replace("\\n", "\n").Replace("\"\"", "\"");
        }

        private static string[] SplitCsvLine(string line)
        {
            var result = new List<string>();
            var sb = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    sb.Append('"');
                    inQuotes = !inQuotes;
                }
                else if (c == ';' && !inQuotes)
                {
                    result.Add(sb.ToString());
                    sb.Clear();
                }
                else
                {
                    sb.Append(c);
                }
            }
            result.Add(sb.ToString());
            return result.ToArray();
        }
    }
}