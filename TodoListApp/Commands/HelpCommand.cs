namespace TodoListApp.Commands;

public sealed class HelpCommand : ICommand
{
    public void Execute()
    {
        Console.WriteLine("help                 — список команд");
        Console.WriteLine("profile              — показать профиль");
        Console.WriteLine("add \"текст\"          — добавить задачу");
        Console.WriteLine("add --multiline      — добавить многострочную задачу (конец: !end)");
        Console.WriteLine("view [-i] [-s] [-d]  — показать задачи с выбранными столбцами");
        Console.WriteLine("read <индекс>        — показать задачу полностью");
        Console.WriteLine("done <индекс>        — отметить задачу выполненной");
        Console.WriteLine("delete <индекс>      — удалить задачу");
        Console.WriteLine("update <индекс> \"текст\" — изменить задачу");
        Console.WriteLine("exit                 — завершить работу");
    }
}
