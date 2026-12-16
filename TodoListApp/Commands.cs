public class HelpCommand : ICommand
{
    public void Execute() => Console.WriteLine("""
help — справка, profile — профиль, exit — выход
add "текст" — добавить задачу
add -m или --multiline — ввод до отдельной строки !end
view — список задач. Флаги можно объединять, например view -is
-i --index — индекс, -s --status — статус, -d --update-date — дата
-a --all — все столбцы
read 0 — полный текст
status 0 completed — изменить статус
Статусы: notstarted, inprogress, completed, postponed, failed
update 0 "текст" — изменить, delete 0 — удалить
""");
}

public class ExitCommand : ICommand
{
    public void Execute() => Console.WriteLine("До свидания!");
}

public class ProfileCommand : ICommand
{
    public required Profile Profile { get; init; }
    public void Execute()
    {
        FileManager.SaveProfile(Profile, FileManager.ProfilePath);
        Console.WriteLine(Profile.GetInfo());
    }
}

public class AddCommand : ICommand
{
    public required TodoList Todos { get; init; }
    public required string Text { get; init; }
    public bool IsMultiline { get; init; }

    public void Execute() => Todos.Add(new TodoItem(IsMultiline ? Multiline() : Text));

    private static string Multiline()
    {
        var lines = new List<string>();
        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line == null) throw new FormatException("Ввод прерван.");
            if (line == "!end") break;
            lines.Add(line);
        }
        string text = string.Join("\n", lines);
        if (string.IsNullOrWhiteSpace(text)) throw new FormatException("Пустая задача.");
        return text;
    }
}

public class ViewCommand : ICommand
{
    public required TodoList Todos { get; init; }
    public bool ShowIndex { get; init; }
    public bool ShowDone { get; init; }
    public bool ShowDate { get; init; }

    public void Execute() => Todos.View(ShowIndex, ShowDone, ShowDate);
}

public class ReadCommand : ICommand
{
    public required TodoList Todos { get; init; }
    public int Index { get; init; }
    public void Execute() => Console.WriteLine(Todos[Index].GetFullInfo());
}

public class UpdateCommand : ICommand
{
    public required TodoList Todos { get; init; }
    public int Index { get; init; }
    public required string Text { get; init; }
    public void Execute() => Todos[Index].UpdateText(Text);
}

public class DeleteCommand : ICommand
{
    public required TodoList Todos { get; init; }
    public int Index { get; init; }
    public void Execute() => Todos.Delete(Index);
}

public class StatusCommand : ICommand
{
    public required TodoList Todos { get; init; }
    public int Index { get; init; }
    public TodoStatus Status { get; init; }
    public void Execute() => Todos.SetStatus(Index, Status);
}
