using System;

namespace TodoListApp
{
    public class HelpCommand : ICommand
    {
        public void Execute()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("  help                               - список команд");
            Console.WriteLine("  profile                            - данные пользователя");
            Console.WriteLine("  add [--multiline | -m]             - добавить задачу");
            Console.WriteLine("  view [флаги]                       - просмотр задач (-i, -s, -d, -a)");
            Console.WriteLine("  read <индекс>                      - прочитать задачу полностью");
            Console.WriteLine("  done <индекс>                      - отметить выполненной");
            Console.WriteLine("  update <индекс> \"текст\"            - обновить текст");
            Console.WriteLine("  delete <индекс>                    - удалить задачу");
            Console.WriteLine("  exit                               - выход");
        }
    }
}