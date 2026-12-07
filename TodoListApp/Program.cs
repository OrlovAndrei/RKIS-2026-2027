using System;
using System.Collections.Generic;

internal class Program
{
    private const int SplitLimit = 2;
    private const int IndexOffset = 1;

    private const string AuthorsMessage = "Работу выполнили Козлов и Голубев";
    private const string MultilineEndMarker = "!end";

    private const string CmdHelp = "help";
    private const string CmdProfile = "profile";
    private const string CmdAdd = "add";
    private const string CmdView = "view";
    private const string CmdRead = "read";
    private const string CmdDone = "done";
    private const string CmdDelete = "delete";
    private const string CmdUpdate = "update";
    private const string CmdExit = "exit";

    private const string FlagMultiline = "--multiline";
    private const string FlagMultilineAlt = "--multi-line";
    private const string FlagMultilineShort = "-m";

    private const string FlagIndex = "--index";
    private const string FlagStatus = "--status";
    private const string FlagUpdateDate = "--update-date";
    private const string FlagAll = "--all";

    private static Profile userProfile = null!;
    private static TodoList todoList = new TodoList();

    private static void Main()
    {
        Console.WriteLine(AuthorsMessage);
        RegisterUser();
        Console.WriteLine($"Введите {CmdHelp}, чтобы увидеть список команд.");

        bool isRunning = true;

        while (isRunning)
        {
            Console.Write("Введите команду: ");
            string? rawInput = Console.ReadLine();

            if (rawInput == null)
            {
                break;
            }

            string input = rawInput.Trim();
            if (string.IsNullOrWhiteSpace(input))
            {
                continue;
            }

            isRunning = ProcessCommand(input);
        }
    }

    private static void RegisterUser()
    {
        Console.Write("Введите имя: ");
        string firstName = (Console.ReadLine() ?? string.Empty).Trim();

        Console.Write("Введите фамилию: ");
        string lastName = (Console.ReadLine() ?? string.Empty).Trim();

        Console.Write("Введите год рождения: ");
        int birthYear;
        while (!int.TryParse(Console.ReadLine(), out birthYear))
        {
            Console.Write("Некорректный год. Введите целое число: ");
        }

        userProfile = new Profile(firstName, lastName, birthYear);
        Console.WriteLine($"Добавлен пользователь {userProfile.GetInfo()}");
    }

    private static bool ProcessCommand(string input)
    {
        string[] parts = input.Split(' ', SplitLimit, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
        {
            return true;
        }

        string action = parts[0].ToLower();
        string arguments = parts.Length > 1 ? parts[1].Trim() : string.Empty;

        switch (action)
        {
            case CmdHelp:
                ShowHelp();
                break;

            case CmdProfile:
                ShowProfile();
                break;

            case CmdAdd:
                AddTask(arguments);
                break;

            case CmdView:
                ViewTasks(arguments);
                break;

            case CmdRead:
                ReadTask(arguments);
                break;

            case CmdDone:
                MarkTaskDone(arguments);
                break;

            case CmdDelete:
                DeleteTask(arguments);
                break;

            case CmdUpdate:
                UpdateTask(arguments);
                break;

            case CmdExit:
                Console.WriteLine("Программа завершена.");
                return false;

            default:
                Console.WriteLine($"Неизвестная команда. Введите {CmdHelp}.");
                break;
        }

        return true;
    }

    private static void ShowHelp()
    {
        Console.WriteLine("Доступные команды:");
        Console.WriteLine($"{CmdHelp} - список команд");
        Console.WriteLine($"{CmdProfile} - данные пользователя");
        Console.WriteLine($"{CmdAdd} \"текст задачи\" - добавить однострочную задачу");
        Console.WriteLine($"{CmdAdd} {FlagMultiline} ({FlagMultilineShort}) - добавить многострочную задачу (завершение: {MultilineEndMarker})");
        Console.WriteLine($"{CmdView} [флаги] - показать таблицу задач (по умолчанию только текст)");
        Console.WriteLine($"  {FlagIndex}, -i - показать индекс");
        Console.WriteLine($"  {FlagStatus}, -s - показать статус");
        Console.WriteLine($"  {FlagUpdateDate}, -d - показать дату последнего изменения");
        Console.WriteLine($"  {FlagAll}, -a - показать все колонки (короткие флаги можно комбинировать, например -is)");
        Console.WriteLine($"{CmdRead} <idx> - показать полный текст, статус и дату задачи");
        Console.WriteLine($"{CmdDone} <idx> - отметить задачу выполненной");
        Console.WriteLine($"{CmdDelete} <idx> - удалить задачу");
        Console.WriteLine($"{CmdUpdate} <idx> \"новый текст\" - обновить текст задачи");
        Console.WriteLine($"{CmdExit} - выход");
    }

    private static void ShowProfile()
    {
        Console.WriteLine(userProfile.GetInfo());
    }

    private static void AddTask(string arguments)
    {
        string normalizedArg = arguments.Trim().ToLower();
        string taskText;

        if (normalizedArg == FlagMultiline ||
            normalizedArg == FlagMultilineAlt ||
            normalizedArg == FlagMultilineShort)
        {
            taskText = ReadMultilineTaskText();
        }
        else
        {
            taskText = ExtractTaskText(arguments);
        }

        if (string.IsNullOrWhiteSpace(taskText))
        {
            Console.WriteLine("Введите текст задачи.");
            return;
        }

        TodoItem newItem = new TodoItem(taskText);
        todoList.Add(newItem);

        Console.WriteLine("Задача добавлена.");
    }

    private static string ReadMultilineTaskText()
    {
        Console.WriteLine($"Многострочный режим. Введите {MultilineEndMarker} на новой строке для завершения:");
        List<string> lines = new List<string>();

        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();

            if (line == null || line.Trim() == MultilineEndMarker)
            {
                break;
            }

            lines.Add(line);
        }

        return string.Join("\n", lines);
    }

    private static void ViewTasks(string arguments)
    {
        if (!TryParseViewFlags(arguments, out bool showIndex, out bool showDone, out bool showDate))
        {
            return;
        }

        todoList.View(showIndex, showDone, showDate);
    }

    private static bool TryParseViewFlags(
        string arguments,
        out bool showIndex,
        out bool showStatus,
        out bool showDate)
    {
        showIndex = false;
        showStatus = false;
        showDate = false;

        if (string.IsNullOrWhiteSpace(arguments))
        {
            return true;
        }

        string[] tokens = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (string rawToken in tokens)
        {
            string token = rawToken.ToLower();

            if (token.StartsWith("--"))
            {
                switch (token)
                {
                    case FlagIndex:
                        showIndex = true;
                        break;
                    case FlagStatus:
                        showStatus = true;
                        break;
                    case FlagUpdateDate:
                        showDate = true;
                        break;
                    case FlagAll:
                        showIndex = true;
                        showStatus = true;
                        showDate = true;
                        break;
                    default:
                        Console.WriteLine($"Неизвестный флаг: {rawToken}");
                        return false;
                }
            }
            else if (token.StartsWith("-") && token.Length > 1)
            {
                for (int i = 1; i < token.Length; i++)
                {
                    switch (token[i])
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
                            Console.WriteLine($"Неизвестный флаг: -{token[i]}");
                            return false;
                    }
                }
            }
            else
            {
                Console.WriteLine($"Некорректный параметр: {rawToken}");
                return false;
            }
        }

        return true;
    }

    private static void ReadTask(string arguments)
    {
        if (!TryParseTaskIndex(arguments, out int index))
        {
            return;
        }

        TodoItem? item = todoList.GetItem(index);
        if (item != null)
        {
            Console.WriteLine($"Задача #{index + IndexOffset}:");
            Console.WriteLine(item.GetFullInfo());
        }
    }

    private static void MarkTaskDone(string arguments)
    {
        if (!TryParseTaskIndex(arguments, out int index))
        {
            return;
        }

        TodoItem? item = todoList.GetItem(index);
        if (item != null)
        {
            item.MarkDone();
            Console.WriteLine($"Задача {index + IndexOffset} отмечена как выполненная.");
        }
    }

    private static void DeleteTask(string arguments)
    {
        if (!TryParseTaskIndex(arguments, out int index))
        {
            return;
        }

        if (todoList.Delete(index))
        {
            Console.WriteLine($"Задача {index + IndexOffset} удалена.");
        }
    }

    private static void UpdateTask(string arguments)
    {
        string[] parts = arguments.Split(' ', SplitLimit, StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length < SplitLimit)
        {
            Console.WriteLine($"Неверный формат. Используйте: {CmdUpdate} <idx> \"новый текст\"");
            return;
        }

        if (!TryParseTaskIndex(parts[0], out int index))
        {
            return;
        }

        string newText = ExtractTaskText(parts[1]);

        if (string.IsNullOrWhiteSpace(newText))
        {
            Console.WriteLine("Новый текст задачи не может быть пустым.");
            return;
        }

        TodoItem? item = todoList.GetItem(index);
        if (item != null)
        {
            item.UpdateText(newText);
            Console.WriteLine($"Задача {index + IndexOffset} обновлена.");
        }
    }

    private static bool TryParseTaskIndex(string? rawIndex, out int arrayIndex)
    {
        arrayIndex = -1;

        if (string.IsNullOrWhiteSpace(rawIndex) || !int.TryParse(rawIndex.Trim(), out int userIndex))
        {
            Console.WriteLine("Укажите корректный номер задачи.");
            return false;
        }

        int targetIndex = userIndex - IndexOffset;

        if (targetIndex < 0 || targetIndex >= todoList.Count)
        {
            Console.WriteLine("Задачи с таким номером не существует.");
            return false;
        }

        arrayIndex = targetIndex;
        return true;
    }

    private static string ExtractTaskText(string? rawText)
    {
        return (rawText ?? string.Empty).Trim().Trim('"').Trim();
    }
}