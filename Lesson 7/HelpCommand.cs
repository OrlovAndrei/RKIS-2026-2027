using System;

namespace TodoList
{
    internal class HelpCommand : ICommand
    {
        public void Execute()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("  help                    - список команд");
            Console.WriteLine("  profile                 - данные пользователя");
            Console.WriteLine("  add \"текст задачи\"      - добавить задачу");
            Console.WriteLine("  add --multiline (-m)    - многострочный ввод до !end");
            Console.WriteLine("  view [-i] [-s] [-d] [-a]- таблица задач (--index, --status, --update-date, --all)");
            Console.WriteLine("  read <idx>              - полная информация о задаче");
            Console.WriteLine("  done <idx>              - отметить задачу выполненной");
            Console.WriteLine("  delete <idx>            - удалить задачу по индексу");
            Console.WriteLine("  update <idx> \"new_text\" - обновить текст задачи");
            Console.WriteLine("  exit                    - выход");
        }
    }
}