internal sealed class HelpCommand : ICommand
{
    public void Execute()
    {
        Console.WriteLine("help — показать команды");
        Console.WriteLine("profile | profile edit — показать или изменить профиль");
        Console.WriteLine("add \"текст\" | add --multiline (-m) — добавить задачу");
        Console.WriteLine("view [-isda] — показать задачи с индексом, статусом, датой или всеми полями");
        Console.WriteLine("read <индекс> — показать полную задачу");
        Console.WriteLine("status <индекс> <статус> — notstarted, inprogress, completed, postponed, failed");
        Console.WriteLine("delete <индекс> — удалить задачу");
        Console.WriteLine("update <индекс> \"текст\" — изменить задачу");
        Console.WriteLine("exit — выйти");
    }
}

internal sealed class ProfileCommand : ICommand
{
    public required Profile Profile { get; init; }

    public required string FilePath { get; init; }
    public bool Edit { get; init; }

    public void Execute()
    {
        if (!Edit)
        {
            Console.WriteLine(Profile.GetInfo());
            return;
        }

        Profile? updated = Profile.ReadFromConsole();
        if (updated is not null)
        {
            FileManager.SaveProfile(updated, FilePath);
            Profile.UpdateFrom(updated);
            Console.WriteLine("Профиль обновлён.");
        }
    }
}

internal sealed class ExitCommand : ICommand
{
    public void Execute() => Console.WriteLine("До свидания!");
}

internal sealed class MessageCommand(string message) : ICommand
{
    public void Execute() => Console.WriteLine(message);
}
