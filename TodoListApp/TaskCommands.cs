internal static class TaskCommands
{
    private const int InitialCapacity = 2;
    private const int CapacityMultiplier = 2;
    private const int FirstTaskNumber = 1;
    private const int QuotePartsCount = 3;
    internal const int CommandPartsCount = 2;
    private const string DateFormat = "yyyy-MM-dd HH:mm:ss";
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
        Console.WriteLine("view — показать все задачи");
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
        if (!TryReadTaskText(arguments, out string text))
        {
            Console.WriteLine("Формат: add \"текст задачи\"");
            return;
        }

        ExpandTaskArrays();
        todos[taskCount] = text;
        statuses[taskCount] = false;
        dates[taskCount] = DateTime.Now;
        taskCount++;
        Console.WriteLine("Задача добавлена.");
    }

    internal static void ViewTasks()
    {
        if (taskCount == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        for (int index = 0; index < taskCount; index++)
        {
            string status = statuses[index] ? "сделано" : "не сделано";
            string date = dates[index].ToString(DateFormat);
            Console.WriteLine($"{index + FirstTaskNumber} {todos[index]} {status} {date}");
        }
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
        string[] parts = SplitCommand(arguments);
        if (parts.Length != CommandPartsCount || !TryReadTaskText(parts[1], out string text))
        {
            Console.WriteLine("Формат: update <idx> \"новый текст\"");
            return;
        }

        if (!TryFindTask(parts[0], out int index))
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

    internal static string[] SplitCommand(string line)
    {
        return line.Trim().Split(' ', CommandPartsCount, StringSplitOptions.RemoveEmptyEntries);
    }

    private static bool TryReadTaskText(string arguments, out string text)
    {
        string[] parts = arguments.Trim().Split('"');
        text = parts.Length == QuotePartsCount ? parts[1] : string.Empty;
        return !string.IsNullOrWhiteSpace(text) && parts[0].Length == 0 && parts[2].Length == 0;
    }

    private static bool TryFindTask(string argument, out int index)
    {
        if (int.TryParse(argument, out int taskNumber) && taskNumber >= FirstTaskNumber && taskNumber <= taskCount)
        {
            index = taskNumber - FirstTaskNumber;
            return true;
        }

        index = default;
        return false;
    }
}
