using System;

namespace TodoListApp
{
    class Program
    {
        private const int InitialTaskCapacity = 2;
        private const int ArrayGrowthFactor = 2;

        static void Main(string[] args)
        {
            Console.Write("Введите имя: ");
            string name = Console.ReadLine();

            Console.Write("Введите фамилию: ");
            string surname = Console.ReadLine();

            Console.Write("Введите год рождения: ");
            int birthYear = Convert.ToInt32(Console.ReadLine());

            int currentYear = DateTime.Now.Year;
            int age = currentYear - birthYear;

            Console.WriteLine();
            Console.WriteLine($"Добавлен пользователь {name} {surname}, возраст — {age}");
            Console.WriteLine();

            string[] todos = new string[InitialTaskCapacity];
            int todoCount = 0;

            Console.WriteLine("Введите help для списка команд.");

            while (true)
            {
                Console.Write("> ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    continue;
                }

                string command = GetCommand(input);
                string arguments = GetArguments(input);

                switch (command)
                {
                    case "help":
                        ShowHelp();
                        break;

                    case "profile":
                        ShowProfile(name, surname, birthYear);
                        break;

                    case "add":
                        AddTask(arguments, ref todos, ref todoCount);
                        break;

                    case "view":
                        ViewTasks(todos, todoCount);
                        break;

                    case "exit":
                        Console.WriteLine("Выход из программы...");
                        return;

                    default:
                        Console.WriteLine("Неизвестная команда. Введите help для списка команд.");
                        break;
                }
            }
        }

        static string GetCommand(string input)
        {
            int spaceIndex = input.IndexOf(' ');

            if (spaceIndex == -1)
            {
                return input;
            }

            return input.Substring(0, spaceIndex);
        }

        static string GetArguments(string input)
        {
            int spaceIndex = input.IndexOf(' ');

            if (spaceIndex == -1)
            {
                return "";
            }

            return input.Substring(spaceIndex + 1).Trim();
        }

        static void ShowHelp()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("help     — список всех доступных команд");
            Console.WriteLine("profile  — данные пользователя");
            Console.WriteLine("add      — добавить новую задачу");
            Console.WriteLine("view     — показать все задачи");
            Console.WriteLine("exit     — завершить программу");
        }

        static void ShowProfile(string name, string surname, int birthYear)
        {
            Console.WriteLine($"{name} {surname}, {birthYear}");
        }

        static void AddTask(string taskText, ref string[] todos, ref int todoCount)
        {
            if (string.IsNullOrWhiteSpace(taskText))
            {
                Console.WriteLine("Использование: add \"текст задачи\"");
                return;
            }

            taskText = taskText.Trim('"');

            if (todoCount >= todos.Length)
            {
                ExpandTodos(ref todos);
            }

            todos[todoCount] = taskText;
            todoCount++;

            Console.WriteLine($"Задача \"{taskText}\" добавлена.");
        }

        static void ExpandTodos(ref string[] todos)
        {int newLength = todos.Length * ArrayGrowthFactor;

            Array.Resize(ref todos, newLength);

            Console.WriteLine($"Массив расширен, новая длина: {todos.Length}");
        }

        static void ViewTasks(string[] todos, int todoCount)
        {
            if (todoCount == 0)
            {
                Console.WriteLine("Задач пока нет.");
                return;
            }

            Console.WriteLine("Ваши задачи:");

            for (int i = 0; i < todoCount; i++)
            {
                Console.WriteLine($"{i}. {todos[i]}");
            }
        }
    }
}