namespace TodoListApp;

internal class HelpCommand : ICommand
{
    public void Execute()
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
        Console.WriteLine("status <индекс> <статус> — изменить статус задачи");
        Console.WriteLine("  NotStarted, InProgress, Completed, Postponed, Failed");
        Console.WriteLine("delete <индекс> — удалить задачу");
        Console.WriteLine("update <индекс> \"новый текст\" — изменить задачу");
        Console.WriteLine("read <индекс> — показать полную задачу");
        Console.WriteLine("exit — выход");
    }
}

internal class ProfileCommand : ICommand
{
    public required Profile Profile { get; init; }

    public void Execute()
    {
        Console.WriteLine(Profile.GetInfo());
    }
}

internal class ExitCommand : ICommand
{
    public void Execute()
    {
        Console.WriteLine("До свидания!");
    }
}
