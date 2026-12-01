using System;
using System.Text;

namespace TodoListApp;

internal static class Program
{
    private const int InitialTodoCapacity = 2;
    private const int MinBirthYear = 1900;

    private const string EmptyListMessage = "Список задач пуст.";
    private const string UnknownCommandMessage = "Неизвестная команда. Введите help для списка команд.";
    private const string AddUsageMessage = "Формат команды: add \"текст задачи\"";
    private const string DoneLabel = "сделано";
    private const string NotDoneLabel = "не сделано";
    private const string DateFormat = "dd.MM.yyyy HH:mm";
    private const string MultilineFlag = "--multiline";
    private const string MultilineShortFlag = "-m";
    private const string MultilineEndMarker = "!end";
    private const int ShortTextLength = 30;
    private const string Ellipsis = "...";
    private const string ColumnSeparator = " | ";

    private static void Main()
    {
        Console.WriteLine("TodoListApp");
        Console.WriteLine("Работу выполнила Лагай Аделина.");
        Console.WriteLine();

        string firstName = ReadNonEmptyString("Введите имя: ");
        string lastName = ReadNonEmptyString("Введите фамилию: ");
        int birthYear = ReadBirthYear("Введите год рождения: ");

        string[] todos = new string[InitialTodoCapacity];
        bool[] statuses = new bool[InitialTodoCapacity];
        DateTime[] dates = new DateTime[InitialTodoCapacity];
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
                    AddTodo(ref todos, ref statuses, ref dates, ref todoCount, arguments);
                    break;

                case "view":
                    ViewTodos(todos, statuses, dates, todoCount, arguments);
                    break;

                case "read":
                    ReadTodo(todos, statuses, dates, todoCount, arguments);
                    break;

                case "done":
                    MarkDone(statuses, dates, todoCount, arguments);
                    break;

                case "delete":
                    DeleteTodo(ref todos, ref statuses, ref dates, ref todoCount, arguments);
                    break;

                case "update":
                    UpdateTodo(ref todos, ref dates, todoCount, arguments);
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

    private static void PrintProfile(string firstName, string lastName, int birthYear)
    {
        Console.WriteLine($"{firstName} {lastName}, {birthYear}");
    }

    private static void AddTodo(ref string[] todos, ref bool[] statuses, ref DateTime[] dates, ref int todoCount, string arguments)
    {
        bool isMultiline = HasFlag(arguments, MultilineFlag, MultilineShortFlag);
        string taskText = isMultiline ? ReadMultilineTask() : ExtractTaskText(arguments);

        if (string.IsNullOrWhiteSpace(taskText))
        {
            Console.WriteLine(AddUsageMessage);
            return;
        }

        if (todoCount == todos.Length)
        {
            GrowArrays(ref todos, ref statuses, ref dates);
        }

        todos[todoCount] = taskText;
        statuses[todoCount] = false;
        dates[todoCount] = DateTime.Now;
        todoCount++;

        Console.WriteLine($"Задача добавлена: {taskText}");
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

    private static void GrowArrays(ref string[] todos, ref bool[] statuses, ref DateTime[] dates)
    {
        int newCapacity = todos.Length * 2;

        string[] expandedTodos = new string[newCapacity];
        bool[] expandedStatuses = new bool[newCapacity];
        DateTime[] expandedDates = new DateTime[newCapacity];

        for (int i = 0; i < todos.Length; i++)
        {
            expandedTodos[i] = todos[i];
            expandedStatuses[i] = statuses[i];
            expandedDates[i] = dates[i];
        }

        todos = expandedTodos;
        statuses = expandedStatuses;
        dates = expandedDates;
    }

    private static void ReadTodo(string[] todos, bool[] statuses, DateTime[] dates, int todoCount, string arguments)
    {
        if (!TryParseIndex(arguments, todoCount, out int index))
        {
            Console.WriteLine("Формат команды: read <индекс>");
            return;
        }

        Console.WriteLine($"Задача {index}:");
        Console.WriteLine(todos[index]);
        Console.WriteLine($"Статус: {(statuses[index] ? DoneLabel : NotDoneLabel)}");
        Console.WriteLine($"Последнее изменение: {dates[index].ToString(DateFormat)}");
    }

    private static void ViewTodos(string[] todos, bool[] statuses, DateTime[] dates, int todoCount, string arguments)
    {
        if (todoCount == 0)
        {
            Console.WriteLine(EmptyListMessage);
            return;
        }

        ParseViewFlags(arguments, out bool showIndex, out bool showStatus, out bool showDate);

        int columnCount = 1 + (showIndex ? 1 : 0) + (showStatus ? 1 : 0) + (showDate ? 1 : 0);

        string[] headers = new string[columnCount];
        int column = 0;

        if (showIndex)
        {
            headers[column++] = "#";
        }

        headers[column++] = "Задача";

        if (showStatus)
        {
            headers[column++] = "Статус";
        }

        if (showDate)
        {
            headers[column] = "Обновлено";
        }

        string[][] rows = new string[todoCount][];

        for (int i = 0; i < todoCount; i++)
        {
            string[] cells = new string[columnCount];
            int cell = 0;

            if (showIndex)
            {
                cells[cell++] = i.ToString();
            }

            cells[cell++] = ShortenText(todos[i]);

            if (showStatus)
            {
                cells[cell++] = statuses[i] ? DoneLabel : NotDoneLabel;
            }

            if (showDate)
            {
                cells[cell] = dates[i].ToString(DateFormat);
            }

            rows[i] = cells;
        }

        PrintTable(headers, rows);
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

    private static string ShortenText(string text)
    {
        string singleLine = text.Replace('\r', ' ').Replace('\n', ' ');

        if (singleLine.Length <= ShortTextLength)
        {
            return singleLine;
        }

        return singleLine[..ShortTextLength] + Ellipsis;
    }

    private static void PrintTable(string[] headers, string[][] rows)
    {
        int[] widths = new int[headers.Length];

        for (int i = 0; i < headers.Length; i++)
        {
            widths[i] = headers[i].Length;
        }

        foreach (string[] row in rows)
        {
            for (int i = 0; i < row.Length; i++)
            {
                widths[i] = Math.Max(widths[i], row[i].Length);
            }
        }

        PrintTableRow(headers, widths);

        int totalWidth = 0;

        for (int i = 0; i < widths.Length; i++)
        {
            totalWidth += widths[i];
        }

        totalWidth += ColumnSeparator.Length * (widths.Length - 1);
        Console.WriteLine(new string('-', totalWidth));

        foreach (string[] row in rows)
        {
            PrintTableRow(row, widths);
        }
    }

    private static void PrintTableRow(string[] cells, int[] widths)
    {
        for (int i = 0; i < cells.Length; i++)
        {
            Console.Write(cells[i].PadRight(widths[i]));

            if (i < cells.Length - 1)
            {
                Console.Write(ColumnSeparator);
            }
        }

        Console.WriteLine();
    }

    private static void MarkDone(bool[] statuses, DateTime[] dates, int todoCount, string arguments)
    {
        if (!TryParseIndex(arguments, todoCount, out int index))
        {
            Console.WriteLine("Формат команды: done <индекс>");
            return;
        }

        statuses[index] = true;
        dates[index] = DateTime.Now;

        Console.WriteLine($"Задача {index} отмечена как выполненная.");
    }

    private static void UpdateTodo(ref string[] todos, ref DateTime[] dates, int todoCount, string arguments)
    {
        string[] parts = arguments.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length < 2 || !int.TryParse(parts[0], out int index))
        {
            Console.WriteLine("Формат команды: update <индекс> \"новый текст\"");
            return;
        }

        if (todoCount == 0)
        {
            Console.WriteLine(EmptyListMessage);
            return;
        }

        if (index < 0 || index >= todoCount)
        {
            Console.WriteLine($"Ошибка: индекс должен быть от 0 до {todoCount - 1}.");
            return;
        }

        string newText = ExtractTaskText(parts[1]);

        if (string.IsNullOrWhiteSpace(newText))
        {
            Console.WriteLine("Ошибка: новый текст задачи не может быть пустым.");
            return;
        }

        todos[index] = newText;
        dates[index] = DateTime.Now;

        Console.WriteLine($"Задача {index} обновлена.");
    }

    private static void DeleteTodo(ref string[] todos, ref bool[] statuses, ref DateTime[] dates, ref int todoCount, string arguments)
    {
        if (!TryParseIndex(arguments, todoCount, out int index))
        {
            Console.WriteLine("Формат команды: delete <индекс>");
            return;
        }

        for (int i = index; i < todoCount - 1; i++)
        {
            todos[i] = todos[i + 1];
            statuses[i] = statuses[i + 1];
            dates[i] = dates[i + 1];
        }

        todoCount--;
        todos[todoCount] = string.Empty;
        statuses[todoCount] = false;
        dates[todoCount] = default;

        Console.WriteLine($"Задача {index} удалена.");
    }

    private static bool TryParseIndex(string arguments, int todoCount, out int index)
    {
        index = -1;

        if (todoCount == 0)
        {
            Console.WriteLine(EmptyListMessage);
            return false;
        }

        if (!int.TryParse(arguments.Trim(), out int parsedIndex))
        {
            return false;
        }

        if (parsedIndex < 0 || parsedIndex >= todoCount)
        {
            Console.WriteLine($"Ошибка: индекс должен быть от 0 до {todoCount - 1}.");
            return false;
        }

        index = parsedIndex;
        return true;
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