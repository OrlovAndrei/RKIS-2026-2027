namespace TodoListApp;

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
