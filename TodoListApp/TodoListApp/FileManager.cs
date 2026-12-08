using System;
using System.IO;

// FileManager — статический класс для работы с файлами и папками (Лекция 8 «Работа с файлами»).
// Сохраняет данные программы между запусками: профиль пользователя и список задач.
// Все пути собираются через Path.Combine, чтобы не склеивать строки вручную.
static class FileManager
{
    // Папка data рядом с тем местом, откуда запущена программа
    public static string DataDirPath = Path.Combine(Directory.GetCurrentDirectory(), "data");

    // Файл профиля пользователя
    public static string ProfileFilePath = Path.Combine(DataDirPath, "profile.txt");

    // CSV-файл со списком задач
    public static string TodoFilePath = Path.Combine(DataDirPath, "todo.csv");

    // Проверяет существование папки с данными, если её нет — создаёт
    public static void EnsureDataDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath))
        {
            Directory.CreateDirectory(dirPath);
            Console.WriteLine("Создана папка для данных: " + dirPath);
        }
    }

    // Сохраняет все задачи в CSV-файл
    // Формат строки: Index;Text;IsDone;LastUpdate
    public static void SaveTodos(TodoList todos, string filePath)
    {
        // Один элемент массива — одна строка файла
        string[] lines = new string[todos.Count];

        for (int i = 0; i < todos.Count; i++)
        {
            TodoItem item = todos.GetItem(i);

            // Дата в формате из задания,
            // статус приводим к нижнему регистру — true/false
            lines[i] = $"{i};{EscapeCsv(item.Text)};{item.IsDone.ToString().ToLower()};{item.LastUpdate:yyyy-MM-ddTHH:mm:ss}";
        }

        // WriteAllLines перезаписывает файл целиком
        File.WriteAllLines(filePath, lines);
    }

    // Экранирует текст задачи для CSV: обрамляет кавычками,
    // удваивает кавычки внутри текста и заменяет переносы строки на \n
    private static string EscapeCsv(string text)
    {
        return "\"" + text.Replace("\"", "\"\"").Replace("\n", "\\n") + "\"";
    }

    // Загружает задачи из CSV-файла и собирает из них новый TodoList
    // Формат строки: Index;Text;IsDone;LastUpdate
    public static TodoList LoadTodos(string filePath)
    {
        TodoList todos = new TodoList();

        // Перед чтением проверяем, что файл существует
        if (!File.Exists(filePath))
            return todos;

        string[] lines = File.ReadAllLines(filePath);

        foreach (string line in lines)
        {
            // Пустые строки пропускаем
            if (line == "")
                continue;

            string[] parts = line.Split(';');

            if (parts.Length < 4)
                continue;

            // Статус и дата всегда последние два столбца
            int last = parts.Length - 1;
            string dateText = parts[last];
            string doneText = parts[last - 1];

            // parts[0] — индекс, он не нужен: задачи добавляются по порядку.
            // Текст может содержать ';' — склеиваем средние части обратно
            string escapedText = parts[1];
            for (int i = 2; i <= last - 2; i++)
                escapedText = escapedText + ";" + parts[i];

            bool isDone = bool.Parse(doneText);
            DateTime lastUpdate = DateTime.Parse(dateText);
            string text = UnescapeCsv(escapedText);

            // Восстановление через второй конструктор TodoItem
            todos.Add(new TodoItem(text, isDone, lastUpdate));
        }

        return todos;
    }

    // Обратное преобразование текста задачи из CSV:
    // снимает обрамляющие кавычки, возвращает переносы и удвоенные кавычки
    private static string UnescapeCsv(string text)
    {
        return text.Trim('"').Replace("\\n", "\n").Replace("\"\"", "\"");
    }

    // Сохраняет профиль пользователя в profile.txt 
    // Формат строки: FirstName;LastName;BirthYear
    public static void SaveProfile(Profile profile, string filePath)
    {
        string line = $"{profile.FirstName};{profile.LastName};{profile.BirthYear}";

        // WriteAllText перезаписывает файл целиком
        File.WriteAllText(filePath, line);
    }

    // Загружает профиль пользователя из profile.txt
    // Если файла нет или он пустой — возвращает null
    public static Profile? LoadProfile(string filePath)
    {
        // Перед чтением проверяем, что файл существует
        if (!File.Exists(filePath))
            return null;

        // Trim убирает случайные пробелы и переводы строк по краям
        string line = File.ReadAllText(filePath).Trim();

        if (line == "")
            return null; // пустой файл — профиля ещё нет

        string[] parts = line.Split(';');

        if (parts.Length < 3)
            return null; // битая строка — считаем профиля нет

        string firstName = parts[0];
        string lastName = parts[1];
        int birthYear = int.Parse(parts[2]);

        // Собираем объект Profile из сохранённых данных
        return new Profile(firstName, lastName, birthYear);
    }
}