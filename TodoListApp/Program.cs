using System;
using System.Text;

namespace TodoListApp;

internal static class Program
{
    private const int MinBirthYear = 1900;

    private const string UnknownCommandMessage = "Неизвестная команда. Введите help для списка команд.";
    private const string AddUsageMessage = "Формат команды: add \"текст задачи\"";
    private const string MultilineFlag = "--multiline";
    private const string MultilineShortFlag = "-m";
    private const string MultilineEndMarker = "!end";

    private static void Main()
    {
        Console.WriteLine("TodoListApp");
        Console.WriteLine("Работу выполнила Лагай Аделина.");
        Console.WriteLine();

        string firstName = ReadNonEmptyString("Введите имя: ");
        string lastName = ReadNonEmptyString("Введите фамилию: ");
        int birthYear = ReadBirthYear("Введите год рождения: ");

        Profile profile = new(firstName, lastName, birthYear);
        TodoList todoList = new();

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
                    Console.WriteLine(profile.GetInfo());
                    break;

                case "add":
                    AddTodo(todoList, arguments);
                    break;

                case "view":
                    ViewTodos(todoList, arguments);
                    break;

                case "read":
                    ReadTodo(todoList, arguments);
                    break;

                case "done":
                    MarkDone(todoList, arguments);
                    break;

                case "delete":
                    DeleteTodo(todoList, arguments);
                    break;

                case "update":
                    UpdateTodo(todoList, arguments);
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
        Console.WriteLine("             add --multiline | -m — многострочный ввод до !end;");
        Console.WriteLine("  view     — показать задачи; флаги: --index/-i, --status/-s,");
        Console.WriteLine("             --update-date/-d, --all/-a (можно комбинировать, например -is);");
        Console.WriteLine("  read     — показать полный текст задачи (read <индекс>);");
        Console.WriteLine("  done     — отметить задачу выполненной (done <индекс>);");
        Console.WriteLine("  delete   — удалить задачу (delete <индекс>);");
        Console.WriteLine("  update   — изменить текст задачи (update <индекс> \"новый текст\");");
        Console.WriteLine("  exit     — завершить работу программы.");
    }

    private static void AddTodo(TodoList todoList, string arguments)
    {
        bool isMultiline = HasFlag(arguments, MultilineFlag, MultilineShortFlag);
        string taskText = isMultiline ? ReadMultilineTask() : ExtractTaskText(arguments);

        if (string.IsNullOrWhiteSpace(taskText))
        {
            Console.WriteLine(AddUsageMessage);
            return;
        }

        try
        {
            TodoItem item = new(taskText);
            todoList.Add(item);
            Console.WriteLine($"Задача добавлена: {item.Text}");
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine($"Ошибка: {exception.Message}");
        }
    }

    private static void ViewTodos(TodoList todoList, string arguments)
    {
        ParseViewFlags(arguments, out bool showIndex, out bool showStatus, out bool showDate);
        todoList.View(showIndex, showStatus, showDate);
    }

    private static void ReadTodo(TodoList todoList, string arguments)
    {
        if (!TryParseIndex(arguments, todoList.Count, out int index))
        {
            Console.WriteLine("Формат команды: read <индекс>");
            return;
        }

        Console.WriteLine(todoList.GetItem(index).GetFullInfo());
    }

    private static void MarkDone(TodoList todoList, string arguments)
    {
        if (!TryParseIndex(arguments, todoList.Count, out int index))
        {
            Console.WriteLine("Формат команды: done <индекс>");
            return;
        }

        todoList.GetItem(index).MarkDone();
        Console.WriteLine($"Задача {index} отмечена как выполненная.");
    }

    private static void DeleteTodo(TodoList todoList, string arguments)
    {
        if (!TryParseIndex(arguments, todoList.Count, out int index))
        {
            Console.WriteLine("Формат команды: delete <индекс>");
            return;
        }

        todoList.Delete(index);
        Console.WriteLine($"Задача {index} удалена.");
    }

    private static void UpdateTodo(TodoList todoList, string arguments)
    {
        string[] parts = arguments.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length < 2 || !int.TryParse(parts[0], out int index))
        {
            Console.WriteLine("Формат команды: update <индекс> \"новый текст\"");
            return;
        }

        if (index < 0 || index >= todoList.Count)
        {
            Console.WriteLine($"Ошибка: индекс должен быть от 0 до {todoList.Count - 1}.");
            return;
        }

        string newText = ExtractTaskText(parts[1]);

        if (string.IsNullOrWhiteSpace(newText))
        {
            Console.WriteLine("Ошибка: новый текст задачи не может быть пустым.");
            return;
        }

        try
        {
            todoList.GetItem(index).UpdateText(newText);
            Console.WriteLine($"Задача {index} обновлена.");
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine($"Ошибка: {exception.Message}");
        }
    }

    private static string ReadMultilineTask()
    {
        Console.WriteLine($"Введите текст задачи. Для завершения введите {MultilineEndMarker}.");

        StringBuilder builder = new();
        bool isFirstLine = true;

        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();

            if (line is null || string.Equals(line.Trim(), MultilineEndMarker, StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            if (!isFirstLine)
            {
                builder.Append('\n');
            }

            builder.Append(line);
            isFirstLine = false;
        }

        return builder.ToString();
    }

    private static void ParseViewFlags(string arguments, out bool showIndex, out bool showStatus, out bool showDate)
    {
        showIndex = false;
        showStatus = false;
        showDate = false;

        string[] tokens = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (string token in tokens)
        {
            if (token.StartsWith("--", StringComparison.Ordinal))
            {
                switch (token.ToLowerInvariant())
                {
                    case "--index":
                        showIndex = true;
                        break;
                    case "--status":
                        showStatus = true;
                        break;
                    case "--update-date":
                        showDate = true;
                        break;
                    case "--all":
                        showIndex = true;
                        showStatus = true;
                        showDate = true;
                        break;
                    default:
                        Console.WriteLine($"Неизвестный флаг: {token}");
                        break;
                }

                continue;
            }

            if (token.StartsWith('-') && token.Length > 1)
            {
                foreach (char flag in token[1..])
                {
                    switch (char.ToLowerInvariant(flag))
                    {
                        case 'i':
                            showIndex = true;
                            break;
                        case 's':
                            showStatus = true;
                            break;
                        case 'd':
                            showDate = true;
                            break;
                        case 'a':
                            showIndex = true;
                            showStatus = true;
                            showDate = true;
                            break;
                        default:
                            Console.WriteLine($"Неизвестный флаг: -{flag}");
                            break;
                    }
                }
            }
        }
    }

    private static bool HasFlag(string arguments, params string[] flags)
    {
        string[] tokens = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (string token in tokens)
        {
            foreach (string flag in flags)
            {
                if (string.Equals(token, flag, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
        }

        return false;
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

    private static bool TryParseIndex(string arguments, int itemCount, out int index)
    {
        index = -1;

        if (itemCount == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return false;
        }

        if (!int.TryParse(arguments.Trim(), out int parsedIndex))
        {
            return false;
        }

        if (parsedIndex < 0 || parsedIndex >= itemCount)
        {
            Console.WriteLine($"Ошибка: индекс должен быть от 0 до {itemCount - 1}.");
            return false;
        }

        index = parsedIndex;
        return true;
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