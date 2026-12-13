using System;

namespace TodoListApp
{
    public class HelpCommand : ICommand
    {
        public void Execute()
        {
            Console.WriteLine("\nДоступные команды:");
            Console.WriteLine("  help                 - показать справку по командам");
            Console.WriteLine("  profile              - показать информацию о профиле");
            Console.WriteLine("  add <текст задачи>   - добавить задачу (или ввести текст после команды)");
            Console.WriteLine("  view                 - показать список задач (простой вид)");
            Console.WriteLine("  view -t              - показать список задач (таблица)");
            Console.WriteLine("  done <номер>         - отметить задачу выполненной");
            Console.WriteLine("  delete <номер>       - удалить задачу по номеру");
            Console.WriteLine("  exit                 - выйти из программы");
        }
    }
}