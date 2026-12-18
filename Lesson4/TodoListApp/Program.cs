using System;

namespace TodoListApp
{
    class Program
    {
        const int InitialCapacity = 2;
        const int ResizeMultiplier = 2;

        static string firstName;
        static string lastName;
        static int birthYear;

        static string[] todos = new string[InitialCapacity];
        static bool[] statuses = new bool[InitialCapacity];
        static DateTime[] dates = new DateTime[InitialCapacity];
        static int taskCount = 0;

        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнил Матущенко Илья Станиславович, группа 3831.9");
            ReadUserProfile();

            while (true)
            {
                Console.Write("\nВведите команду: ");
                string input = Console.ReadLine();
                if (input == null) break;

                if (input == "help")
                {
                    ShowHelp();
                }
                else if (input == "profile")
                {
                    ShowProfile();
                }
                else if (input.StartsWith("add "))
                {
                    AddTask(input);
                }
                else if (input == "view")
                {
                    ViewTasks();
                }
                else if (input.StartsWith("done "))
                {
                    MarkDone(input);
                }
                else if (input.StartsWith("delete "))
                {
                    DeleteTask(input);
                }
                else if (input.StartsWith("update "))
                {
                    UpdateTask(input);
                }
                else if (input == "exit")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Неизвестная команда");
                }
            }
        }

        static void ReadUserProfile()
        {
            Console.Write("Введите имя: ");
            firstName = Console.ReadLine();

            Console.Write("Введите фамилию: ");
            lastName = Console.ReadLine();

            Console.Write("Введите год рождения: ");
            birthYear = int.Parse(Console.ReadLine());

            int age = DateTime.Now.Year - birthYear;
            Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");
        }

        static void ShowHelp()
        {
            Console.WriteLine("help - список команд");
            Console.WriteLine("profile - данные пользователя");
            Console.WriteLine("add \"текст задачи\" - добавить задачу");
            Console.WriteLine("view - показать все задачи");
            Console.WriteLine("done <idx> - отметить задачу выполненной");
            Console.WriteLine("delete <idx> - удалить задачу");
            Console.WriteLine("update <idx> \"новый текст\" - обновить задачу");
            Console.WriteLine("exit - выход");
        }

        static void ShowProfile()
        {
            Console.WriteLine($"{firstName} {lastName}, {birthYear}");
        }

        static string ExtractQuotedText(string input)
        {
            string[] parts = input.Split('"');
            if (parts.Length >= 2)
            {
                return parts[1];
            }
            string[] sp = input.Split(' ', 2);
            return sp.Length > 1 ? sp[1] : "";
        }

        static void ExpandArrays()
        {
            int newSize = todos.Length * ResizeMultiplier;
            string[] newTodos = new string[newSize];
            bool[] newStatuses = new bool[newSize];
            DateTime[] newDates = new DateTime[newSize];

            for (int i = 0; i < todos.Length; i++)
            {
                newTodos[i] = todos[i];
                newStatuses[i] = statuses[i];
                newDates[i] = dates[i];
            }

            todos = newTodos;
            statuses = newStatuses;
            dates = newDates;
        }

        static void AddTask(string input)
        {
            string text = ExtractQuotedText(input);
            if (taskCount >= todos.Length)
            {
                ExpandArrays();
            }
            todos[taskCount] = text;
            statuses[taskCount] = false;
            dates[taskCount] = DateTime.Now;
            taskCount++;
            Console.WriteLine("Задача добавлена");
        }

        static void ViewTasks()
        {
            for (int i = 0; i < taskCount; i++)
            {
                string st = statuses[i] ? "сделано" : "не сделано";
                Console.WriteLine($"{i} {todos[i]} {st} {dates[i]}");
            }
        }

        static void MarkDone(string input)
        {
            string[] parts = input.Split(' ');
            int idx = int.Parse(parts[1]);
            if (idx < 0 || idx >= taskCount)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            statuses[idx] = true;
            dates[idx] = DateTime.Now;
            Console.WriteLine("Задача отмечена выполненной");
        }

        static void DeleteTask(string input)
        {
            string[] parts = input.Split(' ');
            int idx = int.Parse(parts[1]);
            if (idx < 0 || idx >= taskCount)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            for (int i = idx; i < taskCount - 1; i++)
            {
                todos[i] = todos[i + 1];
                statuses[i] = statuses[i + 1];
                dates[i] = dates[i + 1];
            }
            taskCount--;
            todos[taskCount] = null;
            statuses[taskCount] = false;
            dates[taskCount] = default;
            Console.WriteLine("Задача удалена");
        }

        static void UpdateTask(string input)
        {
            string[] parts = input.Split(' ');
            int idx = int.Parse(parts[1]);
            if (idx < 0 || idx >= taskCount)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            string newText = ExtractQuotedText(input);
            todos[idx] = newText;
            dates[idx] = DateTime.Now;
            Console.WriteLine("Задача обновлена");
        }
    }
}
