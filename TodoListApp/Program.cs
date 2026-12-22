using System.Text;

namespace TodoListApp;

internal class Program
{
    private const string MultilineEnd = "!end";
    private static readonly char[] Separators = { ' ', '\t' };

    private static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("TodoListApp — Илья Зуев и Литовченко, группа 2122");

        Profile? profile = ReadProfile();
        if (profile == null)
        {
            return;
        }

        Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}");
        Console.WriteLine("Введите help для списка команд.");
        RunCommands(new TodoList(), profile);
    }

    private static Profile? ReadProfile()
    {
        Console.Write("Имя: ");
        string? firstName = Console.ReadLine()?.Trim();
        Console.Write("Фамилия: ");
        string? lastName = Console.ReadLine()?.Trim();
        Console.Write("Год рождения: ");
        string? yearInput = Console.ReadLine();

        int currentYear = DateTime.Now.Year;
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
        {
            Console.WriteLine("Введите имя и фамилию.");
            return null;
        }

        if (!int.TryParse(yearInput, out int birthYear) || birthYear < 1 || birthYear > currentYear)
        {
            Console.WriteLine("Введите корректный год рождения.");
            return null;
        }

        return new Profile(firstName, lastName, birthYear);
    }

    private static void RunCommands(TodoList todos, Profile profile)
    {
        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();
            if (input == null)
            {
                return;
            }

            var (command, arguments) = GetCommand(input);
            switch (command)
            {
                case "":
                    break;

                case "help":
                    ShowHelp();
                    break;

                case "profile":
                    Console.WriteLine(profile.GetInfo());
                    break;

                case "add":
                    AddTask(todos, arguments);
                    break;

                case "view":
                    ViewTasks(todos, arguments);
                    break;

                case "done":
                    CompleteTask(todos, arguments);
                    break;

                case "delete":
                    DeleteTask(todos, arguments);
                    break;

                case "update":
                    UpdateTask(todos, arguments);
                    break;

                case "read":
                    ReadTask(todos, arguments);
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

    private static void ShowHelp()
    {
        Console.WriteLine("help — список команд");
        Console.WriteLine("profile — данные пользователя");
        Console.WriteLine("add \"текст задачи\" — добавить задачу");
        Console.WriteLine("add --multiline или -m — добавить несколько строк до !end");
        Console.WriteLine("view [флаги] — показать таблицу задач");
        Console.WriteLine("  -i, --index         индекс");
        Console.WriteLine("  -s, --status        статус");
        Console.WriteLine("  -d, --update-date   дата изменения");
        Console.WriteLine("  -a, --all           все колонки");
        Console.WriteLine("  Флаги можно объединять: view -is");
        Console.WriteLine("done <индекс> — отметить задачу выполненной");
        Console.WriteLine("delete <индекс> — удалить задачу");
        Console.WriteLine("update <индекс> \"новый текст\" — изменить задачу");
        Console.WriteLine("read <индекс> — показать полную задачу");
        Console.WriteLine("exit — выход");
    }

    private static void AddTask(TodoList todos, string arguments)
    {
        string? text;
        switch (arguments)
        {
            case "-m":
            case "--multiline":
            case "--multi-line":
                text = ReadMultilineTask();
                break;

            default:
                text = GetTaskText(arguments);
                break;
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            Console.WriteLine("Введите текст в кавычках или используйте add -m.");
            return;
        }

        todos.Add(new TodoItem(text));
        Console.WriteLine("Задача добавлена.");
    }

    private static string? ReadMultilineTask()
    {
        Console.WriteLine("Введите текст задачи. Для завершения введите !end.");
        var text = new StringBuilder();
        bool firstLine = true;

        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line == null)
            {
                return null;
            }

            if (line == MultilineEnd)
            {
                return text.ToString();
            }

            if (!firstLine)
            {
                text.Append('\n');
            }

            text.Append(line);
            firstLine = false;
        }
    }

    private static void ViewTasks(TodoList todos, string arguments)
    {
        if (TryGetViewFlags(arguments, out bool showIndex, out bool showStatus, out bool showDate))
        {
            todos.View(showIndex, showStatus, showDate);
            return;
        }

        Console.WriteLine("Неизвестный флаг команды view. Введите help.");
    }

    private static void CompleteTask(TodoList todos, string arguments)
    {
        if (TryGetIndex(todos, arguments, out int index))
        {
            todos.GetItem(index)!.MarkDone();
            Console.WriteLine("Задача выполнена.");
        }
    }

    private static void ReadTask(TodoList todos, string arguments)
    {
        if (TryGetIndex(todos, arguments, out int index))
        {
            Console.WriteLine(todos.GetItem(index)!.GetFullInfo());
        }
    }

    private static void DeleteTask(TodoList todos, string arguments)
    {
        if (TryGetIndex(todos, arguments, out int index) && todos.Delete(index))
        {
            Console.WriteLine("Задача удалена.");
        }
    }

    private static void UpdateTask(TodoList todos, string arguments)
    {
        var (indexArgument, textArgument) = GetCommand(arguments);
        string? text = GetTaskText(textArgument);
        if (text == null)
        {
            Console.WriteLine("Используйте update <индекс> \"новый текст\".");
            return;
        }

        if (TryGetIndex(todos, indexArgument, out int index))
        {
            todos.GetItem(index)!.UpdateText(text);
            Console.WriteLine("Задача изменена.");
        }
    }

    private static bool TryGetIndex(TodoList todos, string argument, out int index)
    {
        if (int.TryParse(argument, out index) && index >= 0 && index < todos.Count)
        {
            return true;
        }

        Console.WriteLine("Нет задачи с таким индексом.");
        return false;
    }

    private static bool TryGetViewFlags(string arguments, out bool showIndex,
        out bool showStatus, out bool showDate)
    {
        showIndex = false;
        showStatus = false;
        showDate = false;

        foreach (string flag in arguments.Split(Separators, StringSplitOptions.RemoveEmptyEntries))
        {
            string flags = flag switch
            {
                "--index" => "i",
                "--status" => "s",
                "--update-date" => "d",
                "--all" => "a",
                _ when flag.StartsWith('-') && !flag.StartsWith("--") => flag[1..],
                _ => ""
            };

            if (flags.Length == 0)
            {
                return false;
            }

            foreach (char letter in flags)
            {
                switch (letter)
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
                        return false;
                }
            }
        }

        return true;
    }

    private static (string Command, string Arguments) GetCommand(string input)
    {
        string[] parts = input.Split(Separators, 2, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
        {
            return ("", "");
        }

        string arguments = parts.Length == 2 ? parts[1].Trim() : "";
        return (parts[0], arguments);
    }

    private static string? GetTaskText(string arguments)
    {
        if (arguments.Length < 2 || arguments[0] != '"' || arguments[^1] != '"')
        {
            return null;
        }

        string text = arguments[1..^1].Trim();
        return text.Length == 0 ? null : text;
    }
}
