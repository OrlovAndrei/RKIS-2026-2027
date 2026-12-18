internal static class TaskCommands
{
    private const int InitialCapacity = 2;
    private const int CapacityMultiplier = 2;
    private const string IndexError = "Задача с таким номером не найдена.";

    private static string?[] todos = new string?[InitialCapacity];
    private static bool[] statuses = new bool[InitialCapacity];
    private static DateTime[] dates = new DateTime[InitialCapacity];
    private static int taskCount;

    internal static void ShowHelp()
    {
        Console.WriteLine("help — показать список команд");
        Console.WriteLine("profile — показать данные пользователя");
        Console.WriteLine("add \"текст задачи\" — добавить задачу");
        Console.WriteLine("add --multiline | -m — ввести многострочную задачу до строки !end");
        Console.WriteLine("view — показать текст задач в таблице");
        Console.WriteLine("  --index | -i — номер, --status | -s — статус");
        Console.WriteLine("  --update-date | -d — дата, --all | -a — все колонки");
        Console.WriteLine("  Короткие флаги можно объединять, например view -is");
        Console.WriteLine("read <idx> — показать полный текст, статус и дату");
        Console.WriteLine("done <idx> — отметить задачу сделанной");
        Console.WriteLine("delete <idx> — удалить задачу");
        Console.WriteLine("update <idx> \"новый текст\" — изменить текст задачи");
        Console.WriteLine("exit — выйти из программы");
    }

    internal static void ShowProfile(string firstName, string lastName, int birthYear)
    {
        Console.WriteLine($"{firstName} {lastName}, {birthYear}");
    }

    internal static void AddTask(string arguments)
    {
        string? text;
        if (CommandArguments.IsMultiline(arguments))
        {
            text = ConsoleInput.ReadMultiline();
        }
        else if (CommandArguments.TryReadText(arguments, out string singleLine))
        {
            text = singleLine;
        }
        else
        {
            Console.WriteLine("Формат: add \"текст задачи\" или add --multiline");
            return;
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            Console.WriteLine("Задача не добавлена. Нужен непустой текст и строка !end для окончания многострочного ввода.");
            return;
        }

        ExpandTaskArrays();
        todos[taskCount] = text;
        statuses[taskCount] = false;
        dates[taskCount] = DateTime.Now;
        taskCount++;
        Console.WriteLine("Задача добавлена.");
    }

    internal static void ViewTasks(string arguments)
    {
        if (!CommandArguments.TryReadViewFlags(arguments, out bool showIndex, out bool showStatus, out bool showDate))
        {
            Console.WriteLine("Неизвестный флаг команды view. Введите help.");
            return;
        }

        if (taskCount == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        TodoDisplay.WriteHeader(showIndex, showStatus, showDate);
        for (int index = 0; index < taskCount; index++)
        {
            TodoDisplay.WriteRow(
                (index + 1).ToString(),
                TodoDisplay.ShortText(todos[index] ?? ""),
                TodoDisplay.Status(statuses[index]),
                TodoDisplay.Date(dates[index]),
                showIndex, showStatus, showDate);
        }
    }

    internal static void ReadTask(string arguments)
    {
        if (!TryFindTask(arguments, out int index))
        {
            Console.WriteLine(IndexError);
            return;
        }

        Console.WriteLine(todos[index]);
        Console.WriteLine($"Статус: {TodoDisplay.Status(statuses[index])}");
        Console.WriteLine($"Дата последнего изменения: {TodoDisplay.Date(dates[index])}");
    }

    internal static void CompleteTask(string arguments)
    {
        if (!TryFindTask(arguments, out int index))
        {
            Console.WriteLine(IndexError);
            return;
        }

        statuses[index] = true;
        dates[index] = DateTime.Now;
        Console.WriteLine("Задача сделана.");
    }

    internal static void DeleteTask(string arguments)
    {
        if (!TryFindTask(arguments, out int index))
        {
            Console.WriteLine(IndexError);
            return;
        }

        for (int nextIndex = index + 1; nextIndex < taskCount; nextIndex++)
        {
            todos[nextIndex - 1] = todos[nextIndex];
            statuses[nextIndex - 1] = statuses[nextIndex];
            dates[nextIndex - 1] = dates[nextIndex];
        }

        taskCount--;
        todos[taskCount] = null;
        statuses[taskCount] = false;
        dates[taskCount] = default;
        Console.WriteLine("Задача удалена.");
    }

    internal static void UpdateTask(string arguments)
    {
        if (!CommandArguments.TryReadUpdate(arguments, out int index, out string text))
        {
            Console.WriteLine("Формат: update <idx> \"новый текст\"");
            return;
        }

        if (index >= taskCount)
        {
            Console.WriteLine(IndexError);
            return;
        }

        todos[index] = text;
        dates[index] = DateTime.Now;
        Console.WriteLine("Задача обновлена.");
    }

    internal static void Exit()
    {
        Console.WriteLine("До свидания!");
    }

    private static void ExpandTaskArrays()
    {
        if (taskCount < todos.Length)
        {
            return;
        }

        int newCapacity = todos.Length * CapacityMultiplier;
        var newTodos = new string?[newCapacity];
        var newStatuses = new bool[newCapacity];
        var newDates = new DateTime[newCapacity];

        for (int index = 0; index < taskCount; index++)
        {
            newTodos[index] = todos[index];
            newStatuses[index] = statuses[index];
            newDates[index] = dates[index];
        }

        todos = newTodos;
        statuses = newStatuses;
        dates = newDates;
    }

    private static bool TryFindTask(string argument, out int index)
    {
        return CommandArguments.TryReadIndex(argument, out index) && index < taskCount;
    }
}
