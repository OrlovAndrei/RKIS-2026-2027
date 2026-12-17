
using System;

namespace TodoListApp
{
    public class HelpCommand : ICommand
    {
        public void Execute()
        {
            Console.WriteLine();
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("  help                         - показать справку по командам");
            Console.WriteLine("  profile                      - показать информацию о профиле");
            Console.WriteLine("  add <текст задачи>           - добавить задачу");
            Console.WriteLine("  view                         - показать список задач");
            Console.WriteLine("  view -t                      - показать список задач (таблица)");
            Console.WriteLine("  status <номер> <статус>      - изменить статус задачи");
            Console.WriteLine("  delete <номер>               - удалить задачу");
            Console.WriteLine("  undo                         - отменить последнее действие");
            Console.WriteLine("  redo                         - повторить отменённое действие");
            Console.WriteLine("  exit                         - выйти из программы");

            Console.WriteLine();
            Console.WriteLine("Доступные статусы:");
            Console.WriteLine("  notstarted");
            Console.WriteLine("  inprogress");
            Console.WriteLine("  completed");
            Console.WriteLine("  postponed");
            Console.WriteLine("  failed");
            Console.WriteLine();
        }

        public void Unexecute()
        {
            // Команда справки не изменяет данные.
        }
    }
}
