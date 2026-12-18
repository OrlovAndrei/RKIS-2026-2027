using System;

namespace TodoListApp.Commands
{
    public class HelpCommand : ICommand
    {
        public void Execute()
        {
            Console.WriteLine("help - список команд");
            Console.WriteLine("profile [-o|--out] - данные пользователя или выход из профиля");
            Console.WriteLine("add \"текст\" / add -m (--multiline) - добавить задачу");
            Console.WriteLine("view [-i|--index] [-s|--status] [-d|--update-date] [-a|--all] - показать задачи");
            Console.WriteLine("read <idx> - полный текст задачи");
            Console.WriteLine("status <idx> <NotStarted|InProgress|Completed|Postponed|Failed> - изменить статус");
            Console.WriteLine("delete <idx> - удалить задачу");
            Console.WriteLine("update <idx> \"новый текст\" - обновить задачу");
            Console.WriteLine("undo - отменить последнюю команду");
            Console.WriteLine("redo - повторить отмененную команду");
            Console.WriteLine("exit - выход");
        }

        public void Unexecute()
        {
        }
    }
}
