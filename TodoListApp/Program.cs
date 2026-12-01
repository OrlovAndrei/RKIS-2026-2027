using System;

namespace TodoListApp
{
    class Program
    {
        
        private const int InitialArraySize = 10;
        private const int ArrayGrowthFactor = 2;
        private const string DateFormat = "dd.MM.yyyy HH:mm";

        static void Main(string[] args)
        {
            Console.WriteLine("работу выполнил Горячев В.Д.");

            //массивы
            string[] todos = new string[InitialArraySize];
            bool[] statuses = new bool[InitialArraySize];
            DateTime[] dates = new DateTime[InitialArraySize];
            int count = 0; 

            ShowMenu();

            // Основа проги
            while (true)
            {
                Console.Write("\nВведите команду: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) continue;

                string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string command = parts[0].ToLower();

                if (command == "exit")
                {
                    break;
                }
                else if (command == "add" && parts.Length > 1)
                {
                    string taskText = string.Join(" ", parts, 1, parts.Length - 1);
                    // Здесь будем вызывать метод AddTask (добавим позже)
                    Console.WriteLine("Команда add пока не реализована");
                }
                else if (command == "view")
                {
                    // Здесь будем вызывать метод ViewTasks (добавим позже)
                }
                else if (command == "done" && parts.Length > 1)
                {
                    // Здесь будем вызывать метод DoneTask
                }
                else if (command == "delete" && parts.Length > 1)
                {
                    // Здесь будем вызывать метод DeleteTask
                }
                else if (command == "update" && parts.Length > 2)
                {
                    // Здесь будем вызывать метод UpdateTask
                }
                else
                {
                    Console.WriteLine("Неизвестная команда или неверный формат.");
                }
            }
        }

        // Вынос меню в отдельный метод
        static void ShowMenu()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("add <текст> - добавить задачу");
            Console.WriteLine("view - показать задачи");
            Console.WriteLine("done <индекс> - отметить выполненной");
            Console.WriteLine("delete <индекс> - удалить задачу");
            Console.WriteLine("update <индекс> \"новый текст\" - обновить текст");
            Console.WriteLine("exit - выход");
        }
    

        static void Main()
        {
            Console.WriteLine("работу выполнили Иванов и Петров");

            Console.Write("Введите имя: ");
            string a = Console.ReadLine();

            Console.Write("Введите фамилию: ");
            string b = Console.ReadLine();

            Console.Write("Введите год рождения: ");
            string c = Console.ReadLine();
            
            int birthYear = int.Parse(c);
            int currentYear = DateTime.Now.Year;
            int d = currentYear - birthYear;

            Console.WriteLine($"Добавлен новый пользователь: {b} {a}, возраст - {d}");
            
            Console.ReadLine(); 
      
      
        }


    }




}
