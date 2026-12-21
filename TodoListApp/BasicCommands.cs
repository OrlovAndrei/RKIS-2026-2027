internal sealed class HelpCommand : ICommand
{
    public void Execute()
    {
        Console.WriteLine("help — показать команды");
        Console.WriteLine("profile — показать профиль");
        Console.WriteLine("add \"текст\" | add --multiline (-m) — добавить задачу");
        Console.WriteLine("view [-isda] — показать задачи с индексом, статусом, датой или всеми полями");
        Console.WriteLine("read <индекс> — показать полную задачу");
        Console.WriteLine("done <индекс> — отметить задачу сделанной");
        Console.WriteLine("delete <индекс> — удалить задачу");
        Console.WriteLine("update <индекс> \"текст\" — изменить задачу");
        Console.WriteLine("exit — выйти");
    }
}

internal sealed class ProfileCommand : ICommand
{
    public required Profile Profile { get; init; }

    public void Execute() => Console.WriteLine(Profile.GetInfo());
}

internal sealed class ExitCommand : ICommand
{
    public void Execute() => Console.WriteLine("До свидания!");
}

internal sealed class MessageCommand(string message) : ICommand
{
    public void Execute() => Console.WriteLine(message);
}
