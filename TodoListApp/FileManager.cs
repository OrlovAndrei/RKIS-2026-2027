using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace TodoListApp
{
    internal static class FileManager
    {
        private const char CsvSeparator = ';';
        private const string CsvQuote = "\"";
        private const string EscapedCsvQuote = "\"\"";
        private const string NewLine = "\n";
        private const string EscapedNewLine = "\\n";
        private const string DateFormat = "yyyy-MM-dd'T'HH:mm:ss";
        private const string TrueText = "true";
        private const string FalseText = "false";

        // Проверяет существование папки с данными, если её нет — создаёт
        public static void EnsureDataDirectory(string dirPath)
        {
            if (!Directory.Exists(dirPath))
                Directory.CreateDirectory(dirPath);
        }

        // Сохраняет данные пользователя в файл: имя, фамилия, год рождения — по строке
        public static void SaveProfile(Profile profile, string filePath)
        {
            // если файла нет — создаём его
            if (!File.Exists(filePath))
                File.WriteAllText(filePath, "");

            string[] lines = { profile.FirstName, profile.LastName, profile.BirthYear.ToString() };
            File.WriteAllLines(filePath, lines);
        }

        // Загружает данные пользователя, возвращает null, если файла нет или данные неполные
        public static Profile LoadProfile(string filePath)
        {
            if (!File.Exists(filePath))
                return null;

            string[] lines = File.ReadAllLines(filePath);
            if (lines.Length < 3 || !int.TryParse(lines[2], out int birthYear))
                return null;

            return new Profile(lines[0], lines[1], birthYear);
        }

        // Сохраняет задачи в CSV: Index;Text;IsDone;LastUpdate
        public static void SaveTodos(TodoList todos, string filePath)
        {
            // если файла нет — создаём его
            if (!File.Exists(filePath))
                File.WriteAllText(filePath, "");

            List<string> lines = new List<string>();
            int index = 0;

            foreach (TodoItem item in todos)
            {
                string isDoneText = item.IsDone ? TrueText : FalseText;
                string dateText = item.LastUpdate.ToString(DateFormat, CultureInfo.InvariantCulture);

                lines.Add(index + CsvSeparator.ToString() + EscapeCsv(item.Text) + CsvSeparator + isDoneText + CsvSeparator + dateText);
                index++;
            }

            File.WriteAllLines(filePath, lines);
        }

        // Загружает задачи из CSV, некорректные строки пропускаются
        public static TodoList LoadTodos(string filePath)
        {
            TodoList todos = new TodoList();

            if (!File.Exists(filePath))
                return todos;

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                // Text может содержать ';', поэтому берём поля по краям строки
                int firstSeparator = line.IndexOf(CsvSeparator);
                int lastSeparator = line.LastIndexOf(CsvSeparator);
                if (firstSeparator == -1 || lastSeparator == firstSeparator)
                    continue;

                int middleSeparator = line.LastIndexOf(CsvSeparator, lastSeparator - 1);
                if (middleSeparator <= firstSeparator)
                    continue;

                string textPart = line.Substring(firstSeparator + 1, middleSeparator - firstSeparator - 1);
                string isDonePart = line.Substring(middleSeparator + 1, lastSeparator - middleSeparator - 1);
                string datePart = line.Substring(lastSeparator + 1);

                if (!bool.TryParse(isDonePart, out bool isDone))
                    continue;

                if (!DateTime.TryParseExact(datePart, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime lastUpdate))
                    continue;

                todos.Add(new TodoItem(UnescapeCsv(textPart), isDone, lastUpdate));
            }

            return todos;
        }

        // Оборачивает текст в кавычки, удваивает кавычки внутри и заменяет переносы строк на \n
        private static string EscapeCsv(string text)
        {
            return CsvQuote + text.Replace(CsvQuote, EscapedCsvQuote).Replace(NewLine, EscapedNewLine) + CsvQuote;
        }

        // Обратное преобразование: убирает внешние кавычки, возвращает переносы строк и кавычки
        private static string UnescapeCsv(string text)
        {
            if (text.Length >= 2 && text.StartsWith(CsvQuote) && text.EndsWith(CsvQuote))
                text = text.Substring(1, text.Length - 2);

            return text.Replace(EscapedNewLine, NewLine).Replace(EscapedCsvQuote, CsvQuote);
        }
    }
}
