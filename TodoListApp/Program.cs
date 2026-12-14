
using System;
using System.Collections.Generic;

class Program
{
    private const int InitialCapacity = 2;
    private const int GrowthFactor = 2;

    private static string[] todos = new string[InitialCapacity];
    private static bool[] statuses = new bool[InitialCapacity];
    private static DateTime[] dates = new DateTime[InitialCapacity];
    private static int count = 0;

    static void Main()
    {
        Console.WriteLine("Работу выполнила Резниченко Даша.");

        Console.Write("Введите имя: ");
        string firstName = Console.ReadLine() ?? "";

        Console.Write("Введите фамилию: ");
        string lastName = Console.ReadLine() ?? "";

        Console.Write("Введите год рождения: ");
        string birthYear = Console.ReadLine() ?? "";

        while (true)
        {
            Console.Write("\nВведите команду: ");
            string command = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(command))
                continue;

            string[] parts = command.Split(
                ' ', 2, StringSplitOptions.RemoveEmptyEntries);

            string action = parts[0].ToLower();

            switch (action)
            {
                case "help":
                    ShowHelp();
                    break;

                case "profile":
                    ShowProfile(firstName, lastName, birthYear);
                    break;

                case "add":
                    AddTodo(parts);
                    break;

                case "view":
                    string[] flags = parts.Length > 1
                        ? parts[1].Split(' ', StringSplitOptions.RemoveEmptyEntries)
                        : Array.Empty<string>();

                    ViewTodos(flags);
                    break;

                case "read":
                    ReadTodo(parts);
                    break;

                case "done":
                    DoneTodo(parts);
                    break;

                case "delete":
                    DeleteTodo(parts);
                    break;

                case "update":
                    UpdateTodo(command);
                    break;

                case "exit":
                    Console.WriteLine("До свидания!");
                    return;

                default:
                    Console.WriteLine("Неизвестная команда. Введите help.");
                    break;
            }
        }
    }

    static void ShowHelp()
    {
        Console.WriteLine("\nДоступные команды:");
        Console.WriteLine("help - список команд");
        Console.WriteLine("profile - данные пользователя");
        Console.WriteLine("add \"текст задачи\" - добавить задачу");
        Console.WriteLine("add --multiline или add -m - многострочная задача");
        Console.WriteLine("view - показать только текст задач");
        Console.WriteLine("view -i или --index - показать индексы");
        Console.WriteLine("view -s или --status - показать статусы");
        Console.WriteLine("view -d или --update-date - показать даты");
        Console.WriteLine("view -a или --all - показать все данные");
        Console.WriteLine("read <номер> - прочитать полную задачу");
        Console.WriteLine("done <номер> - выполнить задачу");
        Console.WriteLine("delete <номер> - удалить задачу");
        Console.WriteLine("update <номер> \"новый текст\" - изменить задачу");
        Console.WriteLine("exit - выход");
    }

    static void ShowProfile(string firstName, string lastName, string birthYear)
    {
        Console.WriteLine($"{firstName} {lastName}, {birthYear}");
    }

    static void AddTodo(string[] parts)
    {
        bool multiline = false;

        if (parts.Length > 1)
        {
            string[] arguments = parts[1].Split(
                ' ', StringSplitOptions.RemoveEmptyEntries);

            multiline = Array.Exists(arguments,
                arg => arg == "--multiline" || arg == "-m");
        }

        string todo;

        if (multiline)
        {
            Console.WriteLine("Вводите строки задачи. Для завершения введите !end.");

            List<string> lines = new List<string>();

            while (true)
            {
                Console.Write("> ");
                string line = Console.ReadLine() ?? "";

                if (line == "!end")
                    break;

                lines.Add(line);
            }

            todo = string.Join("\n", lines);
        }
        else
        {
            if (parts.Length < 2)
            {
                Console.WriteLine("Введите текст задачи.");
                return;
            }

            todo = parts[1].Trim().Trim('"');
        }

        if (string.IsNullOrWhiteSpace(todo))
        {
            Console.WriteLine("Задача не может быть пустой.");
            return;
        }

        if (count == todos.Length)
            ExpandArrays();

        todos[count] = todo;
        statuses[count] = false;
        dates[count] = DateTime.Now;
        count++;

        Console.WriteLine("Задача добавлена.");
    }

    static void ViewTodos(string[] flags)
    {
        bool showIndex = false;
        bool showStatus = false;
        bool showDate = false;

        foreach (string flag in flags)
        {
            switch (flag)
            {
                case "-a":
                case "--all":
                    showIndex = true;
                    showStatus = true;
                    showDate = true;
                    break;

                case "-i":
                case "--index":
                    showIndex = true;
                    break;

                case "-s":
                case "--status":
                    showStatus = true;
                    break;

                case "-d":
                case "--update-date":
                    showDate = true;
                    break;

                default:
                    if (flag.StartsWith("-") && !flag.StartsWith("--"))
                    {
                        foreach (char symbol in flag.Substring(1))
                        {
                            if (symbol == 'i')
                                showIndex = true;
                            else if (symbol == 's')
                                showStatus = true;
                            else if (symbol == 'd')
                                showDate = true;
                            else
                                Console.WriteLine($"Неизвестный флаг: -{symbol}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Неизвестный флаг: {flag}");
                    }
                    break;
            }
        }

        if (count == 0)
        {
            Console.WriteLine("Список пуст.");
            return;
        }

        Console.WriteLine();

        string indexHeader = "Индекс";
        string textHeader = "Текст задачи";
        string statusHeader = "Статус";
        string dateHeader = "Дата изменения";

        Console.Write(
            $"{(showIndex ? indexHeader + " | " : "")}" +
            $"{textHeader.PadRight(30)}");

        if (showStatus)
            Console.Write($" | {statusHeader.PadRight(13)}");

        if (showDate)
            Console.Write($" | {dateHeader}");

        Console.WriteLine();

        Console.WriteLine(new string('-', 30 +
            (showIndex ? 9 : 0) +
            (showStatus ? 18 : 0) +
            (showDate ? 22 : 0)));

        for (int i = 0; i < count; i++)
        {
            string text = todos[i] ?? "";
            text = text.Replace("\n", " ").Replace("\r", "");

            if (text.Length > 30)
                text = text.Substring(0, 30);

            Console.Write(
                $"{(showIndex ? (i + 1).ToString().PadRight(6) + " | " : "")}" +
                $"{text.PadRight(30)}");

            if (showStatus)
            {
                string status = statuses[i] ? "Выполнена" : "Не выполнена";
                Console.Write($" | {status.PadRight(13)}");
            }

            if (showDate)
                Console.Write($" | {dates[i]:dd.MM.yyyy HH:mm}");

            Console.WriteLine();
        }
    }

    static void ReadTodo(string[] parts)
    {
        if (!TryGetIndex(parts, out int index))
            return;

        Console.WriteLine("\nПолный текст задачи:");
        Console.WriteLine(todos[index]);
        Console.WriteLine($"Статус: {(statuses[index] ? "Выполнена" : "Не выполнена")}");
        Console.WriteLine($"Дата изменения: {dates[index]:dd.MM.yyyy HH:mm}");
    }

    static void DoneTodo(string[] parts)
    {
        if (!TryGetIndex(parts, out int index))
            return;

        statuses[index] = true;
        dates[index] = DateTime.Now;

        Console.WriteLine("Задача выполнена.");
    }

    static void DeleteTodo(string[] parts)
    {
        if (!TryGetIndex(parts, out int index))
            return;

        for (int i = index; i < count - 1; i++)
        {
            todos[i] = todos[i + 1];
            statuses[i] = statuses[i + 1];
            dates[i] = dates[i + 1];
        }

        count--;

        todos[count] = "";
        statuses[count] = false;
        dates[count] = default;

        Console.WriteLine("Задача удалена.");
    }

    static void UpdateTodo(string command)
    {
        string[] parts = command.Split(' ', 3);

        if (parts.Length < 3 || !int.TryParse(parts[1], out int number))
        {
            Console.WriteLine("Использование: update <номер> \"новый текст\"");
            return;
        }

        int index = number - 1;
        string newText = parts[2].Trim().Trim('"');

        if (index < 0 || index >= count ||
            string.IsNullOrWhiteSpace(newText))
        {
            Console.WriteLine("Неверный номер или пустой текст.");
            return;
        }

        todos[index] = newText;
        dates[index] = DateTime.Now;

        Console.WriteLine("Задача обновлена.");
    }

    static bool TryGetIndex(string[] parts, out int index)
    {
        index = -1;

        if (parts.Length < 2 ||
            !int.TryParse(parts[1], out int number))
        {
            Console.WriteLine("Укажите номер задачи.");
            return false;
        }

        index = number - 1;

        if (index < 0 || index >= count)
        {
            Console.WriteLine("Задача с таким номером не найдена.");
            return false;
        }

        return true;
    }

    static void ExpandArrays()
    {
        int newSize = todos.Length * GrowthFactor;

        string[] newTodos = new string[newSize];
        bool[] newStatuses = new bool[newSize];
        DateTime[] newDates = new DateTime[newSize];

        for (int i = 0; i < count; i++)
        {
            newTodos[i] = todos[i];
            newStatuses[i] = statuses[i];
            newDates[i] = dates[i];
        }

        todos = newTodos;
        statuses = newStatuses;
        dates = newDates;
    }
}
