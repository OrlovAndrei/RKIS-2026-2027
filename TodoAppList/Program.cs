using System;
using System.Data;
namespace TodoListApp
{
    class Program
    {

        static string firstName;
        static string lastName;
        static int birthYear;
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


            string[] parsed_text = string.Join(" ",parsed_command[1..]).Split('"');
            if (parsed_text.Length != 3)
            {
                Console.WriteLine("Неверный синтаксис, введите help");
                return;
            }
            if (parsed_text[1] == "")
            {
                Console.WriteLine("Текст задачи не может быть пустым!");
                return;
            }
            todos[task_amount] = parsed_text[1];
            statuses[task_amount] = false;
            dates[task_amount] = DateTime.Now;
            task_amount++;
            Console.WriteLine($"Задача под номером {task_amount} добавлена!");
        }
        
        static void CmdDelete(string[] parsed_command)
        {
            if (parsed_command.Length == 1)
            {
                Console.WriteLine("Использование: done Номер задачи");
                return;
            }
            if ((int.TryParse(parsed_command[1],out int task_number)) == false)
            {
                Console.WriteLine("Неверный синтаксис. Введите help для уточнения.");
                return;
            }
            if (task_number - 1 > task_amount - 1 || task_number - 1 < 0)
            {
                Console.WriteLine("Задача не найдена. Для просмотра введите view");
                return;
            }
            for(int i = task_number - 1; i < task_amount - 1; i++)
            {
                todos[i] = todos[i+1];
                statuses[i] = statuses[i+1];
                dates[i] = dates[i+1];
            }
            todos[task_amount-1] = null;
            todos[task_amount-1] = null;
            todos[task_amount-1] = null;

            task_amount--;
            Console.WriteLine($"Задача под номером {task_number} удалена!"); 
        }
        static void CmdUpdate(string[] parsed_command)
        {
            if (parsed_command.Length == 1)
            {
                Console.WriteLine("Использование: done Номер задачи");
                return;
            }
            if ((int.TryParse(parsed_command[1],out int task_number)) == false)
            {
                Console.WriteLine("Неверный синтаксис. Введите help для уточнения.");
                return;
            }
            if (task_number - 1 > task_amount - 1 || task_number - 1 < 0)
            {
                Console.WriteLine("Задача не найдена. Для просмотра введите view");
                return;
            }
            string[] parsed_text = String.Join(" ",parsed_command[2..]).Split('"');
            if (parsed_text.Length != 3)
            {
                Console.WriteLine("Неверный синтаксис. Введите help для уточнения");
                return;
            }
            if (parsed_text[1] == "")
            {
                Console.WriteLine("Текст задачи не может быть пустым!");
                return;
            }
            todos[task_number-1] = parsed_text[1];
            dates[task_number-1] = DateTime.Now;
            Console.WriteLine("Задача успешно обновлена!");
            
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
            Console.WriteLine("add \"Текст задачи\" - добавить новую задачу");
            Console.WriteLine("delete Номер задачи - удалить задачу");
            Console.WriteLine("done Номер задачи - пометить задачу как выполненную");
            Console.WriteLine("update Номер задачи \"Новый текст\" - обновить текст задачи");
            Console.WriteLine("profile - получить данные пользователя");
            Console.WriteLine("view - посмотреть текущие задачи");
            Console.WriteLine("help - помощь");
            Console.WriteLine("exit - выход");
        }
        static void CmdView()
        {
            Console.WriteLine("Текущие задачи:");
            int count = 1;
            foreach(string task in todos)
            {
                if (task != "" && task != null){
                string status = statuses[count - 1] ? "Сделано" : "Не сделано";
                Console.WriteLine($"{count} - \"{task}\" {status} {dates[count - 1]}");
                count++;
                }
            }
        }
        static void CmdProfile()
        {
            Console.WriteLine("Текущий пользователь:");
            Console.WriteLine($"{firstName} {lastName}, {birthYear}");
        }
        
        static void CmdDone(string[] parsed_command)
        {
            if (parsed_command.Length == 1)
            {
                Console.WriteLine("Использование: done Номер задачи");
                return;
            }
            if ((int.TryParse(parsed_command[1],out int task_number)) == false)
            {
                Console.WriteLine("Неверный синтаксис. Введите help для уточнения.");
                return;
            }
            if (task_number - 1 > task_amount - 1 || task_number - 1 < 0)
            {
                Console.WriteLine("Задача не найдена. Для просмотра введите view");
                return;
            }
            statuses[task_number - 1] = true;
            dates[task_number - 1] = DateTime.Now;
            Console.WriteLine($"Задача под номером {task_number} выполнена!");
        }
        static void Main(string[] args)
        
        {
            Console.WriteLine("Работу выполнили Шевченко и Заиченко");
            Console.Write("Введите имя: ");
            firstName = Console.ReadLine();
            Console.Write("Введите фамилию: ");
            lastName = Console.ReadLine();
            Console.Write("Введите год рождения: ");
            birthYear = Convert.ToInt32(Console.ReadLine());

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
                    case "view":
                        CmdView();
                        break;
                    case "profile":
                        CmdProfile();
                        break;

                    case "add":
                        CmdAdd(parsed_command);
                        break;
                    case "delete":
                        CmdDelete(parsed_command);
                        break;

                    case "update":
                        CmdUpdate(parsed_command);
                        break;
                        
                    case "done":
                        CmdDone(parsed_command);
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


