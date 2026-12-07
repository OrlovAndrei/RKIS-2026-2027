using System;
using System.Data;
using System.Text;
using TodoAppList.commands;

namespace TodoAppList
{
    class Program
    {
        static short MAX_FLAGS = 10;
        
        
        static void Main(string[] args)
        
        {
            Console.WriteLine("Работу выполнили Шевченко и Заиченко");
            Console.Write("Введите имя: ");
            string firstName = Console.ReadLine();
            Console.Write("Введите фамилию: ");
            string lastName = Console.ReadLine();
            Console.Write("Введите год рождения: ");
            int birthYear = Convert.ToInt32(Console.ReadLine());

            int currentYear = DateTime.Now.Year;
            int age = currentYear - birthYear;

            Console.WriteLine($"Новый пользователь {firstName} {lastName}, его возраст {age} лет.");

            Profile profile = new Profile(firstName,lastName,birthYear);
            TodoList taskList = new TodoList();

            while (true)
            {
                Console.Write("Введите команду: ");
                string input_string = Console.ReadLine();
                ICommand command = CommandParser.Parse(input_string,taskList,profile);
                if (command != null)
                {
                    command.Execute();
                    if (command.GetType() == typeof(ExitCommand))
                    {
                        break;
                    }
                }
                
            }
        }
    }
}


