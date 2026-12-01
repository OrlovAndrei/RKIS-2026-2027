using System;

namespace TodoListApp;

internal static class Program
{
    private const int InitialTodoCapacity = 2;
    private const int MinBirthYear = 1900;

    private const string EmptyListMessage = "Список задач пуст.";
    private const string UnknownCommandMessage = "Неизвестная команда. Введите help для списка команд.";
    private const string AddUsageMessage = "Формат команды: add \"текст задачи\"";

    private static void Main()
    {
        Console.WriteLine("TodoListApp");
        Console.WriteLine("Работу выполнила Лагай Аделина.");
        Console.WriteLine();

        string firstName = ReadNonEmptyString("Введите имя: ");
        string lastName = ReadNonEmptyString("Введите фамилию: ");
        int birthYear = ReadBirthYear("Введите год рождения: ");

        string[] todos = new string[InitialTodoCapacity];
        int todoCount = 0;

        Console.WriteLine();
        Console.WriteLine("Введите help, чтобы увидеть список команд.");

        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();

            if (input is null)
            {
                break;
            }

            string[] parts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0)
            {
                continue;
            }

            string command = parts[0].ToLowerInvariant();
            string arguments = parts.Length > 1 ? parts[1] : string.Empty;

            switch (command)
            {
                case "help":
                    PrintHelp();
                    break;

                case "profile":
                    PrintProfile(firstName, lastName, birthYear);
                    break;

                case "add":
                    AddTodo(ref todos, ref todoCount, arguments);
                    break;

                case "view":
                    PrintTodos(todos, todoCount);
                    break;

                case "exit":
                    return;

                default:
                    Console.WriteLine(UnknownCommandMessage);
                    break;
            }
        }
    }

    private static void PrintHelp()
    {
        Console.WriteLine("Доступные команды:");
        Console.WriteLine("  help     — показать список команд;");
        Console.WriteLine("  profile  — показать данные пользователя;");
        Console.WriteLine("  add      — добавить задачу (add \"текст задачи\");");
        Console.WriteLine("  view     — показать список задач;");
        Console.WriteLine("  exit     — завершить работу программы.");
    }

    private static void PrintProfile(string firstName, string lastName, int birthYear)
    {
        Console.WriteLine($"{firstName} {lastName}, {birthYear}");
    }

    private static void AddTodo(ref string[] todos, ref int todoCount, string arguments)
    {
        string taskText = ExtractTaskText(arguments);

        if (string.IsNullOrWhiteSpace(taskText))
        {
            Console.WriteLine(AddUsageMessage);
            return;
        }

        if (todoCount == todos.Length)
        {
            GrowArray(ref todos);
        }

        todos[todoCount] = taskText;
        todoCount++;

        Console.WriteLine($"Задача добавлена: {taskText}");
    }

    private static void GrowArray(ref string[] todos)
    {
        string[] expandedTodos = new string[todos.Length * 2];

        for (int i = 0; i < todos.Length; i++)
        {
            expandedTodos[i] = todos[i];
        }

        todos = expandedTodos;
    }

    private static void PrintTodos(string[] todos, int todoCount)
    {
        if (todoCount == 0)
        {
            Console.WriteLine(EmptyListMessage);
            return;
        }

        for (int i = 0; i < todoCount; i++)
        {
            Console.WriteLine($"{i}. {todos[i]}");
        }
    }

    private static string ExtractTaskText(string arguments)
    {
        string taskText = arguments.Trim();

        if (taskText.Length >= 2 && taskText.StartsWith('"') && taskText.EndsWith('"'))
        {
            taskText = taskText[1..^1].Trim();
        }

        return taskText;
    }

    private static string ReadNonEmptyString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }

            Console.WriteLine("Ошибка: значение не может быть пустым.");
        }
    }

    private static int ReadBirthYear(string prompt)
    {
        int currentYear = DateTime.Now.Year;

        while (true)
        {
            Console.Write(prompt);
            string? value = Console.ReadLine();

            if (int.TryParse(value, out int birthYear) && birthYear >= MinBirthYear && birthYear <= currentYear)
            {
                return birthYear;
            }

            Console.WriteLine($"Ошибка: введите целое число от {MinBirthYear} до {currentYear}.");
        }
    }
}