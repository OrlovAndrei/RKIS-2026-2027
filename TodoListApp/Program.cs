using System;

namespace TodoListApp;

internal static class Program
{
    private const int InitialTodoCapacity = 2;

    private static void Main()
    {
        Console.WriteLine("TodoListApp");
        Console.WriteLine("Работу выполнила Лагай Аделина.");
        Console.WriteLine();

        string firstName = ReadNonEmptyString("Введите имя: ");
        string lastName = ReadNonEmptyString("Введите фамилию: ");
        int birthYear = ReadBirthYear("Введите год рождения: ");

        // Задачи хранятся в массиве фиксированной начальной длины.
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
                    Console.WriteLine($"{firstName} {lastName}, {birthYear}");
                    break;

                case "add":
                {
                    string taskText = arguments.Trim();

                    if (taskText.Length >= 2 && taskText.StartsWith('"') && taskText.EndsWith('"'))
                    {
                        taskText = taskText[1..^1].Trim();
                    }

                    if (string.IsNullOrWhiteSpace(taskText))
                    {
                        Console.WriteLine("Ошибка: текст задачи не может быть пустым. Формат: add \"текст задачи\"");
                        break;
                    }

                    // Если массив заполнен, создаём новый вдвое больше и копируем элементы.
                    if (todoCount == todos.Length)
                    {
                        string[] expandedTodos = new string[todos.Length * 2];

                        for (int i = 0; i < todos.Length; i++)
                        {
                            expandedTodos[i] = todos[i];
                        }

                        todos = expandedTodos;
                    }

                    todos[todoCount] = taskText;
                    todoCount++;

                    Console.WriteLine($"Задача добавлена: {taskText}");
                    break;
                }

                case "view":
                    PrintTodos(todos);
                    break;

                case "exit":
                    return;

                default:
                    Console.WriteLine("Неизвестная команда. Введите help для списка команд.");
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

    private static void PrintTodos(string[] todos)
    {
        bool hasTodos = false;

        for (int i = 0; i < todos.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(todos[i]))
            {
                continue;
            }

            Console.WriteLine($"{i}. {todos[i]}");
            hasTodos = true;
        }

        if (!hasTodos)
        {
            Console.WriteLine("Список задач пуст.");
        }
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

            if (int.TryParse(value, out int birthYear) && birthYear >= 1900 && birthYear <= currentYear)
            {
                return birthYear;
            }

            Console.WriteLine($"Ошибка: введите целое число от 1900 до {currentYear}.");
        }
    }
}