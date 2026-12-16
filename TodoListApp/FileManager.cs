using System;
using System.Collections.Generic;
using System.IO;

namespace TodoListApp
{
    public static class FileManager
    {
        public static void EnsureDataDirectory(string dirPath)
        {
            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }
        }

        public static void SaveProfile(Profile profile, string filePath)
        {
            if (profile == null) return;
            string content = $"{profile.FirstName}\n{profile.LastName}\n{profile.BirthYear}";
            File.WriteAllText(filePath, content);
        }

        public static Profile LoadProfile(string filePath)
        {
            if (!File.Exists(filePath)) return null;

            string[] lines = File.ReadAllLines(filePath);
            if (lines.Length >= 3 && int.TryParse(lines[2], out int birthYear))
            {
                return new Profile(lines[0], lines[1], birthYear);
            }
            return null;
        }

                public static void SaveTodos(TodoList todos, string filePath)
        {
            var lines = new List<string>();
            lines.Add("Index;Text;IsDone;LastUpdate");

            int index = 0;
            foreach (TodoItem item in todos)
            {
                string text = item.Text.Replace("\n", "\\n");
                if (text.Contains(";") || text.Contains("\"") || text.Contains("\\n"))
                {
                    text = "\"" + text.Replace("\"", "\"\"") + "\"";
                }

                lines.Add($"{index};{text};{item.Status};{item.LastUpdate:yyyy-MM-ddTHH:mm:ss}");
                index++;
            }

            File.WriteAllLines(filePath, lines);
        }

        public static TodoList LoadTodos(string filePath)
        {
            TodoList list = new TodoList();
            if (!File.Exists(filePath)) return list;

            string[] lines = File.ReadAllLines(filePath);
            int startIndex = (lines.Length > 0 && lines[0].StartsWith("Index;")) ? 1 : 0;

            for (int i = startIndex; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrEmpty(line)) continue;

                string[] parts = line.Split(';');
                if (parts.Length < 4) continue;

                string text = parts[1].Trim('"').Replace("\"\"", "\"").Replace("\\n", "\n");
                TodoStatus status = Enum.TryParse<TodoStatus>(parts[2], true, out TodoStatus parsed) 
                    ? parsed 
                    : TodoStatus.NotStarted;
                DateTime date = DateTime.TryParse(parts[3], out DateTime dt) ? dt : DateTime.Now;

                list.Add(new TodoItem(text, status, date));
            }

            return list;


            
        }



    }



}