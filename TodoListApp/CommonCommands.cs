public class HelpCommand : ICommand
{
    public void Execute()
    {
        Console.WriteLine("add \"текст\" — добавить задачу, view — список");
        Console.WriteLine("add -m или --multiline — ввод нескольких строк до !end");
        Console.WriteLine("status N значение — изменить статус. Пример: status 1 completed");
        Console.WriteLine("Статусы: notstarted, inprogress, completed, postponed, failed");
        Console.WriteLine("delete N — удалить задачу");
        Console.WriteLine("update N \"текст\" — изменить задачу");
        Console.WriteLine("view -i (--index), -s (--status), -d (--update-date), -a (--all). Пример: view -is");
        Console.WriteLine("read N — полный текст, статус и дата");
        Console.WriteLine("profile — профиль, help — справка, exit — выход");
    }
}

public class ProfileCommand : ICommand
{
    public required Profile User { get; init; }

    public void Execute()
    {
        Console.WriteLine(User.GetInfo());
    }
}

public class ExitCommand : ICommand
{
    public void Execute()
    {
        Console.WriteLine("Работа завершена");
    }
}

public class MessageCommand : ICommand
{
    public required string Message { get; init; }

    public void Execute()
    {
        Console.WriteLine(Message);
    }
}
