
using System;

namespace TodoListApp
{
    public class HelpCommand : ICommand
    {
        public void Execute()
        {
            Console.WriteLine("\n--- Список команд ---");

            Console.WriteLine("add - добавить задачу");
            Console.WriteLine("add -m - добавить многострочную задачу");

            Console.WriteLine("view - показать все задачи");
            Console.WriteLine("view -i - показать номера задач");
            Console.WriteLine("view -s - показать статусы");
            Console.WriteLine("view -d - показать даты");
            Console.WriteLine("view -a - показать всю информацию");

            Console.WriteLine("read <номер> - прочитать задачу");
            Console.WriteLine("update <номер> \"текст\" - изменить задачу");
            Console.WriteLine("delete <номер> - удалить задачу");

            Console.WriteLine(
                "status <номер> <статус> - изменить статус задачи"
            );

            Console.WriteLine("\nДоступные статусы:");
            Console.WriteLine("notstarted - не начато");
            Console.WriteLine("inprogress - в процессе");
            Console.WriteLine("completed - выполнено");
            Console.WriteLine("postponed - отложено");
            Console.WriteLine("failed - провалено");

            Console.WriteLine("\nprofile - информация о профиле");
            Console.WriteLine("help - показать список команд");
            Console.WriteLine("exit - выход из программы");

            Console.WriteLine("---------------------");
        }
    }
}
