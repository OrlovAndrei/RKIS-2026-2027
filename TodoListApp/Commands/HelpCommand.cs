using System;

public class HelpCommand : ICommand
{
    public void Execute()
    {
        Console.WriteLine("Доступные команды:");
        Console.WriteLine("help - список команд");
        Console.WriteLine("profile - данные пользователя");
        Console.WriteLine("add \"текст задачи\" - добавить однострочную задачу");
        Console.WriteLine("add --multiline (-m) - добавить многострочную задачу (завершение: !end)");
        Console.WriteLine("view [флаги] - показать таблицу задач (по умолчанию только текст)");
        Console.WriteLine("  --index, -i - показать индекс");
        Console.WriteLine("  --status, -s - показать статус");
        Console.WriteLine("  --update-date, -d - показать дату последнего изменения");
        Console.WriteLine("  --all, -a - показать все колонки (короткие флаги можно комбинировать, например -is)");
        Console.WriteLine("read <idx> - показать полный текст, статус и дату задачи");
        Console.WriteLine("status <idx> <status> - изменить статус задачи (NotStarted, InProgress, Completed, Postponed, Failed)");
        Console.WriteLine("delete <idx> - удалить задачу");
        Console.WriteLine("update <idx> \"новый текст\" - обновить текст задачи");
        Console.WriteLine("exit - выход");
    }
}