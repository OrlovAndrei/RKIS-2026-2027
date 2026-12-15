using System;

namespace TodoListApp
{
    public class HelpCommand : ICommand
    {
        public void Execute()
        {
            Console.WriteLine("help - список команд");
            Console.WriteLine("profile - данные пользователя");
            Console.WriteLine("add \"текст задачи\" - добавить задачу");
            Console.WriteLine("add --multiline или add -m - многострочная задача");
            Console.WriteLine("view -i или --index - показать индекс в таблице");
            Console.WriteLine("view -s или --status - показать статус в таблице");
            Console.WriteLine("view -d или --update-date - показать дату изменения");
            Console.WriteLine("view -a или --all - показать все данные в таблице");
            Console.WriteLine("Флаги view можно комбинировать, например: view -is");
            Console.WriteLine("status <номер задачи> <статус> - изменить статус (NotStarted, InProgress, Completed, Postponed, Failed)");
            Console.WriteLine("delete <номер задачи> - удалить задачу");
            Console.WriteLine("update <номер задачи> \"новый текст\" - обновить задачу");
            Console.WriteLine("read <номер задачи> - прочитать полный текст задачи без обрезки");
            Console.WriteLine("exit - выход");
        }
    }
}
