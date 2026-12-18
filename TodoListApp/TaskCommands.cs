internal static class TaskCommands
{
    private const string IndexError = "Задача с таким номером не найдена.";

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

    internal static void ShowProfile(Profile profile)
    {
        Console.WriteLine(profile.GetInfo());
    }

    internal static void AddTask(string arguments, TodoList todoList)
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

        todoList.Add(new TodoItem(text));
        Console.WriteLine("Задача добавлена.");
    }

    internal static void ViewTasks(string arguments, TodoList todoList)
    {
        if (!CommandArguments.TryReadViewFlags(arguments, out bool showIndex, out bool showStatus, out bool showDate))
        {
            Console.WriteLine("Неизвестный флаг команды view. Введите help.");
            return;
        }

        todoList.View(showIndex, showStatus, showDate);
    }

    internal static void ReadTask(string arguments, TodoList todoList)
    {
        TodoItem? item = FindTask(arguments, todoList);
        if (item is null)
        {
            Console.WriteLine(IndexError);
            return;
        }

        Console.WriteLine(item.GetFullInfo());
    }

    internal static void CompleteTask(string arguments, TodoList todoList)
    {
        TodoItem? item = FindTask(arguments, todoList);
        if (item is null)
        {
            Console.WriteLine(IndexError);
            return;
        }

        item.MarkDone();
        Console.WriteLine("Задача сделана.");
    }

    internal static void DeleteTask(string arguments, TodoList todoList)
    {
        if (!CommandArguments.TryReadIndex(arguments, out int index) || !todoList.Delete(index))
        {
            Console.WriteLine(IndexError);
            return;
        }

        Console.WriteLine("Задача удалена.");
    }

    internal static void UpdateTask(string arguments, TodoList todoList)
    {
        if (!CommandArguments.TryReadUpdate(arguments, out int index, out string text))
        {
            Console.WriteLine("Формат: update <idx> \"новый текст\"");
            return;
        }

        TodoItem? item = todoList.GetItem(index);
        if (item is null)
        {
            Console.WriteLine(IndexError);
            return;
        }

        item.UpdateText(text);
        Console.WriteLine("Задача обновлена.");
    }

    internal static void Exit()
    {
        Console.WriteLine("До свидания!");
    }

    private static TodoItem? FindTask(string arguments, TodoList todoList)
    {
        return CommandArguments.TryReadIndex(arguments, out int index) ? todoList.GetItem(index) : null;
    }
}
