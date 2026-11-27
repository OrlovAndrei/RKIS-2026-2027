using System;

namespace TodoListApp
{
    class Program
    {
        private const int InitialTodosCapacity = 2;

        private static string[] todos = new string[InitialTodosCapacity];
        private static int todosCount = 0;

        private static string firstName = string.Empty;
        private static string lastName = string.Empty;
        private static int birthYear;

        static void Main(string[] args)
        {
            Console.WriteLine("TodoListApp");
            Console.WriteLine("Работу выполнили Левицкий и Лагай");
            Console.WriteLine();

            Console.Write("Введите имя: ");
            firstName = Console.ReadLine() ?? string.Empty;

            Console.Write("Введите фамилию: ");
            lastName = Console.ReadLine() ?? string.Empty;

            Console.Write("Введите год рождения: ");
            string birthYearInput = Console.ReadLine() ?? string.Empty;

            while (!int.TryParse(birthYearInput, out birthYear))
            {
                Console.Write("Некорректный год рождения. Повторите ввод: ");
                birthYearInput = Console.ReadLine() ?? string.Empty;
            }

            int age = DateTime.Now.Year - birthYear;
            Console.WriteLine();
            Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");
            Console.WriteLine("Введите help для списка команд.");

            bool isRunning = true;
            while (isRunning)
            {
                Console.Write("> ");
                string input = (Console.ReadLine() ?? string.Empty).Trim();

                if (input.Length == 0)
                {
                    continue;
                }

                if (input == "exit")
                {
                    isRunning = false;
                }
                else if (input == "help")
                {
                    ShowHelp();
                }
                else if (input == "profile")
                {
                    ShowProfile();
                }
                else if (input.StartsWith("add "))
                {
                    AddTodo(input.Substring(4));
                }
                else if (input == "view")
                {
                    ShowTodos();
                }
                else
                {
                    Console.WriteLine("Неизвестная команда. Введите help для списка команд.");
                }
            }
        }

        private static void ShowHelp()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("  help     - показать список команд");
            Console.WriteLine("  profile  - показать данные пользователя");
            Console.WriteLine("  add \"текст задачи\" - добавить новую задачу");
            Console.WriteLine("  view     - показать все задачи");
            Console.WriteLine("  exit     - завершить программу");
        }

        private static void ShowProfile()
        {
            Console.WriteLine($"{firstName} {lastName}, {birthYear}");
        }

        private static void AddTodo(string arguments)
        {
            string[] parts = arguments.Split('"', StringSplitOptions.RemoveEmptyEntries);
            string text = parts.Length > 0 ? parts[0].Trim() : string.Empty;

            if (text.Length == 0)
            {
                Console.WriteLine("Формат команды: add \"текст задачи\"");
                return;
            }

            if (todosCount >= todos.Length)
            {
                GrowTodosArray();
            }

            todos[todosCount] = text;
            todosCount++;
            Console.WriteLine($"Задача добавлена: {text}");
        }

        private static void ShowTodos()
        {
            if (todosCount == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            for (int i = 0; i < todosCount; i++)
            {
                Console.WriteLine($"{i}. {todos[i]}");
            }
        }

        private static void GrowTodosArray()
        {
            string[] newTodos = new string[todos.Length * 2];
            for (int i = 0; i < todosCount; i++)
            {
                newTodos[i] = todos[i];
            }
            todos = newTodos;
        }
    }
}
