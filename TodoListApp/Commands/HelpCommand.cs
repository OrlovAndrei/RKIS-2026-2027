using System;

namespace TodoListApp
{
    public class HelpCommand : ICommand
    {
        public void Execute()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("  help                         - показать список команд.");
            Console.WriteLine("  profile                      - показать данные пользователя.");
            Console.WriteLine("  profile --out (-o)           - выйти из текущего профиля.");
            Console.WriteLine("  add \"текст\"                  - добавить однострочную задачу.");
            Console.WriteLine("  add --multiline (-m)         - добавить многострочную задачу (завершение: !end).");
            Console.WriteLine("  view [флаги]                 - показать таблицу задач (по умолчанию только текст).");
            Console.WriteLine("       --index, -i             - показать индекс задачи.");
            Console.WriteLine("       --status, -s            - показать статус задачи.");
            Console.WriteLine("       --update-date, -d       - показать дату последнего изменения.");
            Console.WriteLine("       --all, -a               - показать все данные одновременно.");
            Console.WriteLine("  read <индекс>                - показать полный текст задачи, статус и дату.");
            Console.WriteLine("  status <индекс> <статус>     - изменить статус (NotStarted, InProgress, Completed, Postponed, Failed).");
            Console.WriteLine("  delete <индекс>              - удалить задачу.");
            Console.WriteLine("  update <индекс> \"текст\"      - обновить текст задачи.");
            Console.WriteLine("  undo                         - отменить последнюю команду.");
            Console.WriteLine("  redo                         - повторить отменённую команду.");
            Console.WriteLine("  exit                         - выйти из программы.");
        }

        public void Unexecute()
        {
        }
    }
}

