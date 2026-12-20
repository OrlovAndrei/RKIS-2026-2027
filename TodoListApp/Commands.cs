namespace TodoListApp;

internal sealed class AddCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public string Text { get; init; } = "";
    public bool Multiline { get; init; }

    public void Execute()
    {
        string? text = Multiline ? ReadLines() : Text;
        if (text is null)
            return;

        if (string.IsNullOrWhiteSpace(text))
        {
            Console.WriteLine("Текст задачи пуст.");
            return;
        }

        TodoList.Add(new TodoItem(text));
        TodoList.Save();
        Console.WriteLine("Задача добавлена.");
    }

    private static string? ReadLines()
    {
        var text = new System.Text.StringBuilder();
        bool firstLine = true;
        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line is null)
                return null;
            if (line == "!end")
                return text.ToString();

            if (!firstLine)
                text.Append('\n');
            text.Append(line);
            firstLine = false;
        }
    }
}

internal sealed class ViewCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public bool ShowIndex { get; init; }
    public bool ShowStatus { get; init; }
    public bool ShowDate { get; init; }

    public void Execute() => TodoList.View(ShowIndex, ShowStatus, ShowDate);
}

internal sealed class ReadCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public int Index { get; init; }

    public void Execute()
    {
        TodoItem? item = TodoList.GetItem(Index);
        Console.WriteLine(item?.GetFullInfo() ?? "Нет задачи с таким индексом.");
    }
}

internal sealed class StatusCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public int Index { get; init; }
    public TodoStatus Status { get; init; }

    public void Execute()
    {
        if (TodoList.SetStatus(Index, Status))
        {
            TodoList.Save();
            Console.WriteLine("Статус изменён.");
        }
        else
        {
            Console.WriteLine("Нет задачи с таким индексом.");
        }
    }
}

internal sealed class DeleteCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public int Index { get; init; }

    public void Execute()
    {
        if (TodoList.Delete(Index))
        {
            TodoList.Save();
            Console.WriteLine("Задача удалена.");
        }
        else
        {
            Console.WriteLine("Нет задачи с таким индексом.");
        }
    }
}

internal sealed class UpdateCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public int Index { get; init; }
    public required string Text { get; init; }

    public void Execute()
    {
        if (TodoList.GetItem(Index) is not { } item)
        {
            Console.WriteLine("Нет задачи с таким индексом.");
            return;
        }

        item.UpdateText(Text);
        TodoList.Save();
        Console.WriteLine("Текст задачи изменён.");
    }
}

internal sealed class ProfileCommand : ICommand
{
    public required Profile Profile { get; init; }

    public void Execute() => Console.WriteLine(Profile.GetInfo());
}

internal sealed class HelpCommand : ICommand
{
    public void Execute()
    {
        Console.WriteLine("help — список команд");
        Console.WriteLine("profile — имя, фамилия и возраст");
        Console.WriteLine("add \"текст\" | add -m — добавить задачу");
        Console.WriteLine("view [-i] [-s] [-d] [-a] — показать задачи");
        Console.WriteLine("  -i, --index; -s, --status; -d, --update-date; -a, --all");
        Console.WriteLine("status <индекс> <статус> — изменить статус");
        Console.WriteLine("  NotStarted, InProgress, Completed, Postponed, Failed");
        Console.WriteLine("delete <индекс> — удалить задачу");
        Console.WriteLine("update <индекс> \"текст\" — изменить задачу");
        Console.WriteLine("read <индекс> — показать полный текст");
        Console.WriteLine("exit — выйти");
    }
}

internal sealed class ExitCommand : ICommand
{
    public void Execute() => Console.WriteLine("До свидания!");
}

internal sealed class MessageCommand(string? message = null) : ICommand
{
    public void Execute()
    {
        if (message is not null)
            Console.WriteLine(message);
    }
}
