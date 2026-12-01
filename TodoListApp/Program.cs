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
                    AddTask(taskText, ref todos, ref statuses, ref dates, ref count);
                }
                else if (command == "view")
                {
                    ViewTasks(todos, statuses, dates, count);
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

                // Метод для расширения массивов
        static void ExpandArrays(ref string[] todos, ref bool[] statuses, ref DateTime[] dates, int currentCount)
        {
            int newSize = todos.Length * ArrayGrowthFactor;
            
            Array.Resize(ref todos, newSize);
            Array.Resize(ref statuses, newSize);
            Array.Resize(ref dates, newSize);
        }

        // Обработка add
        static void AddTask(string taskText, ref string[] todos, ref bool[] statuses, ref DateTime[] dates, ref int count)
        {
            if (count >= todos.Length)
            {
                ExpandArrays(ref todos, ref statuses, ref dates, count);
            }

            todos[count] = taskText;
            statuses[count] = false;
            dates[count] = DateTime.Now;
            count++;
            
            Console.WriteLine("Задача добавлена.");
        }

                //команда view
        static void ViewTasks(string[] todos, bool[] statuses, DateTime[] dates, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                string statusText = statuses[i] ? "сделано" : "не сделано";
                string dateText = dates[i].ToString(DateFormat);
                Console.WriteLine($"{i} {todos[i]} {statusText} {dateText}");
            }
        }
 


    }




}
