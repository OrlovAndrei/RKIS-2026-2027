namespace TodoListApp.Commands;

public sealed class HelpCommand : ICommand
{
    public void Execute()
    {
        Console.WriteLine("Доступные команды:");
        Console.WriteLine("help - вывести список команд");
        Console.WriteLine("profile - вывести данные пользователя");
        Console.WriteLine("add \"текст задачи\" - добавить задачу");
        Console.WriteLine("add --multiline, --multi-line (-m) - добавить многострочную задачу; завершите ввод строкой !end");
        Console.WriteLine("view [--index (-i)] [--status (-s)] [--update-date (-d)] [--all (-a)] - вывести задачи");
        Console.WriteLine("read <idx> - вывести полную информацию о задаче");
        Console.WriteLine("status <idx> <notstarted|inprogress|completed|postponed|failed> - изменить статус задачи");
        Console.WriteLine("delete <idx> - удалить задачу");
        Console.WriteLine("update <idx> \"новый текст\" - обновить задачу");
        Console.WriteLine("exit - завершить программу");
    }
}
