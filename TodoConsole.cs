using System;
using System.Text;

namespace TodoListApp;

internal sealed class TodoConsole
{
    private const string EndMarker = "!end";
    private const string AddUsage = "Пример: add \"Купить тетрадь\" или add -m";
    private const string UpdateUsage = "Пример: update 0 \"Новый текст\"";
    private static readonly char[] Separators = { ' ', '\t' };
    private readonly Profile _profile;
    private readonly TodoList _todos = new TodoList();

    public TodoConsole(Profile profile) => _profile = profile;

    public void Run()
    {
        Console.WriteLine("Введите help для справки. Индексы начинаются с 0.");
        while (true)
        {
            Console.Write("\n> ");
            string? input = Console.ReadLine()?.Trim();
            if (input == null)
                return;
            if (input.Length == 0)
                continue;

            string[] parts = input.Split(Separators, 2, StringSplitOptions.RemoveEmptyEntries);
            string command = parts[0].ToLowerInvariant();
            string args = parts.Length == 2 ? parts[1].Trim() : "";
            if (args.Length != 0 && (command == "help" || command == "exit" || command == "profile"))
            {
                Console.WriteLine($"Команда {command} не принимает аргументов.");
                continue;
            }

            switch (command)
            {
                case "help": ShowHelp(); break;
                case "profile": ShowProfile(); break;
                case "add": Add(args); break;
                case "view": View(args); break;
                case "read": Read(args); break;
                case "done": Done(args); break;
                case "update": Update(args); break;
                case "delete": Delete(args); break;
                case "exit": Exit(); return;
                default: Console.WriteLine("Неизвестная команда. Введите help."); break;
            }
        }
    }

    private static void ShowHelp()
    {
        Console.WriteLine("help                 Справка по командам");
        Console.WriteLine("profile              Имя, фамилия и возраст");
        Console.WriteLine("add \"текст\"          Добавить задачу");
        Console.WriteLine($"add -m               Вводить строки до {EndMarker} (--multiline, --multi-line)");
        Console.WriteLine("view                 Первые 30 символов каждой задачи");
        Console.WriteLine("  -i, --index        Показать индекс, начиная с 0");
        Console.WriteLine("  -s, --status       Показать статус");
        Console.WriteLine("  -d, --update-date  Показать дату и время изменения");
        Console.WriteLine("  -a, --all          Все столбцы. Флаги можно сочетать: view -is");
        Console.WriteLine("read 0               Показать задачу целиком");
        Console.WriteLine("done 0               Отметить задачу выполненной");
        Console.WriteLine("update 0 \"текст\"     Заменить текст задачи");
        Console.WriteLine("delete 0             Удалить задачу и сдвинуть следующие индексы");
        Console.WriteLine("exit                 Завершить сеанс. Задачи хранятся в памяти.");
    }

    private void ShowProfile() => Console.WriteLine(_profile.GetInfo());

    private static void Exit() => Console.WriteLine("Работа завершена.");

    private static string? QuotedText(string value)
    {
        if (value.Length < 2 || value[0] != '"' || value[value.Length - 1] != '"')
            return null;

        string text = value.Substring(1, value.Length - 2).Trim();
        return text.Length == 0 ? null : text;
    }

    private void Add(string args)
    {
        string? text;
        if (args == "-m" || args == "--multiline" || args == "--multi-line")
        {
            text = ReadLines();
            if (text == null)
                return;
        }
        else
        {
            text = QuotedText(args);
            if (text == null)
            {
                Console.WriteLine(AddUsage);
                return;
            }
        }

        _todos.Add(new TodoItem(text));
        Console.WriteLine($"Добавлена задача с индексом {_todos.Count - 1}.");
    }

    private static string? ReadLines()
    {
        Console.WriteLine($"Введите текст. Для завершения введите {EndMarker} на отдельной строке.");
        var text = new StringBuilder();
        bool firstLine = true;
        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line == null)
            {
                Console.WriteLine("Ввод прерван. Задача не добавлена.");
                return null;
            }
            if (line == EndMarker)
                break;
            if (!firstLine)
                text.Append('\n');
            text.Append(line);
            firstLine = false;
        }
        string result = text.ToString();
        if (!string.IsNullOrWhiteSpace(result))
            return result;
        Console.WriteLine("Текст задачи не может быть пустым.");
        return null;
    }

    private void View(string args)
    {
        bool index = false, status = false, date = false;
        foreach (string flag in args.Split(Separators, StringSplitOptions.RemoveEmptyEntries))
        {
            string keys = flag switch
            {
                "--index" => "i",
                "--status" => "s",
                "--update-date" => "d",
                "--all" => "a",
                _ when flag.StartsWith("-", StringComparison.Ordinal) => flag.Substring(1),
                _ => ""
            };
            if (keys.Length == 0)
            {
                Console.WriteLine($"Неизвестный флаг: {flag}. Введите help.");
                return;
            }
            foreach (char key in keys)
            {
                switch (key)
                {
                    case 'i': index = true; break;
                    case 's': status = true; break;
                    case 'd': date = true; break;
                    case 'a': index = status = date = true; break;
                    default:
                        Console.WriteLine($"Неизвестный флаг: {flag}. Введите help.");
                        return;
                }
            }
        }
        _todos.View(index, status, date);
    }

    private bool TryGetIndex(string value, out int index)
    {
        if (!int.TryParse(value, out index) || index < 0)
        {
            Console.WriteLine("Укажите целый индекс от 0. Пример: read 0");
            return false;
        }
        if (index >= _todos.Count)
        {
            Console.WriteLine("Задача не найдена. Проверьте индексы командой view -i.");
            return false;
        }
        return true;
    }

    private void Read(string args)
    {
        if (TryGetIndex(args, out int index))
            Console.WriteLine(_todos.GetItem(index).GetFullInfo());
    }

    private void Done(string args)
    {
        if (!TryGetIndex(args, out int index))
            return;
        _todos.GetItem(index).MarkDone();
        Console.WriteLine($"Задача {index} выполнена.");
    }

    private void Update(string args)
    {
        string[] parts = args.Split(Separators, 2, StringSplitOptions.RemoveEmptyEntries);
        string? text = parts.Length == 2 ? QuotedText(parts[1].Trim()) : null;
        if (text == null)
        {
            Console.WriteLine(UpdateUsage);
            return;
        }
        if (!TryGetIndex(parts[0], out int index))
            return;
        _todos.GetItem(index).UpdateText(text);
        Console.WriteLine($"Задача {index} обновлена.");
    }

    private void Delete(string args)
    {
        if (!TryGetIndex(args, out int index))
            return;
        _todos.Delete(index);
        Console.WriteLine($"Задача {index} удалена.");
    }
}
