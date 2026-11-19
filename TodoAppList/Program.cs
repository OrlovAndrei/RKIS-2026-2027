using System;
using System.Data;
namespace TodoListApp
{
    class Program
    {

        static int task_amount = 0;
        static string[] todos = new string[2];

        static bool[] statuses = new bool[2];
        
        static DateTime[] dates = new DateTime[2];
        static void CmdAdd(string[] parsed_command)
        {
            if (parsed_command.Length == 1)
                {
                    Console.WriteLine("Использование: add \"Текст задачи\"");
                    return;
                }
                if (todos.Length == task_amount)
                {
                    ExpandArrays();
                }
            todos[task_amount] = parsed_command[1].Trim('"');
            statuses[task_amount] = false;
            dates[task_amount] = DateTime.Now;
            task_amount++;
            Console.WriteLine($"Задача под номером {task_amount} добавлена!");
        }
        static void ExpandArrays()
        {
            string[] todos_backup = new string[todos.Length];
            for(int i = 0;i< todos.Length; i++)
            {
                todos_backup[i] = todos[i];
            }
            todos = new string[todos.Length * 2];
            for(int i = 0;i< todos_backup.Length; i++)
            {
                todos[i] = todos_backup[i];
            }

            bool[] statuses_backup = new bool[statuses.Length];
            for(int i = 0;i< statuses.Length; i++)
            {
                statuses_backup[i] = statuses[i];
            }
            statuses = new bool[statuses.Length * 2];
            for(int i = 0;i< statuses_backup.Length; i++)
            {
                statuses[i] = statuses_backup[i];
            }

            DateTime[] dates_backup = new DateTime[dates.Length];
            for(int i = 0;i< dates.Length; i++)
            {
                dates_backup[i] = dates[i];
            }
            dates = new DateTime[todos.Length * 2];
            for(int i = 0;i< dates_backup.Length; i++)
            {
                dates[i] = dates_backup[i];
            }
        }
        static void CmdHelp()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("help - помощь");
            Console.WriteLine("profile - получить данные пользователя");
            Console.WriteLine("add \"Текст задачи\" - добавить новую задачу");
            Console.WriteLine("view - посмотреть текущие задачи");
            Console.WriteLine("exit - выход");
        }
        static void CmdView()
        {
            Console.WriteLine("Текущие задачи:");
            int count = 1;
            foreach(string task in todos)
            {
                if (task != "" && task != null){
                Console.WriteLine($"{count} - {task}");
                count++;
                }
            }
        }
        static void CmdProfile(string firstName,string lastName,int birthYear)
        {
            Console.WriteLine("Текущий пользователь:");
            Console.WriteLine($"{firstName} {lastName}, {birthYear}");
        }
        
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

            while (true)
            {
                Console.Write("Введите команду: ");
                string command = Console.ReadLine();
                if (command == "")
                {
                    Console.WriteLine("Выберите команду. Введите help для просмотра доступных команд");
                    continue;
                } 
                string[] parsed_command = command.Split();
                switch (parsed_command[0].ToLower())
                {
                    case "help":
                        CmdHelp();
                    break;

                    case "add":
                        CmdAdd(parsed_command);
                        break;

                    case "view":
                        CmdView();
                        break;

                    case "profile":
                        CmdProfile(firstName,lastName,birthYear);
                        break;

                    case "exit":
                        return;

                    default:
                        Console.WriteLine("Неизвестная команда. Введите help для просмотра доступных команд");
                    break;
                }
            }
        }
    }
}


