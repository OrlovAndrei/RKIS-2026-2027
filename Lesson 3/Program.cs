using System;

namespace TodoList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string firstName = "Имя";
            string lastName = "Фамилия";
            int birthYear = 2000;

            string[] todos = new string[2];
            int count = 0; // Сколько задач уже добавлено

            while (true)
            {
                Console.Write("> ");
                string? input = Console.ReadLine();

                if (input == null)
                {
                    break;
                }

                string trimmed = input.Trim();
                if (trimmed.Length == 0)
                {
                    continue;
                }

                string command = GetCommandName(trimmed);

                if (command == "exit")
                {
                    break;
                }
                else if (command == "help")
                {
                    PrintHelp();
                }
                else if (command == "profile")
                {
                    Console.WriteLine($"{firstName} {lastName}, {birthYear}");
                }
                else if (command == "add")
                {
                    string? taskText = ExtractTaskText(trimmed);
                    if (string.IsNullOrWhiteSpace(taskText))
                    {
                        Console.WriteLine("Ошибка: укажите задачу в кавычках. Пример: add \"Купить хлеб\"");
                        continue;
                    }

                    if (count == todos.Length)
                    {
                        int newSize = todos.Length == 0 ? 2 : todos.Length * 2;
                        string[] resized = new string[newSize];

                        for (int i = 0; i < todos.Length; i++)
                        {
                            resized[i] = todos[i];
                        }

                        todos = resized;
                    }

                    todos[count] = taskText;
                    count++;
                    Console.WriteLine("Задача добавлена.");
                }
                else if (command == "view")
                {
                    PrintTodos(todos);
                }
                else
                {
                    Console.WriteLine("Неизвестная команда. Введите 'help' для списка команд.");
                }
            }
        }

        static string GetCommandName(string input)
        {
            string[] parts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            return parts.Length > 0 ? parts[0].ToLower() : string.Empty;
        }

        static string? ExtractTaskText(string input)
        {
            // Ожидаемый формат: add "текст задачи"
            string[] quoteParts = input.Split('"');
            if (quoteParts.Length >= 3 && !string.IsNullOrWhiteSpace(quoteParts[1]))
            {
                return quoteParts[1];
            }

            // Запасной вариант без кавычек: add текст задачи
            string[] spaceParts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            if (spaceParts.Length == 2 && !string.IsNullOrWhiteSpace(spaceParts[1]))
            {
                return spaceParts[1].Trim('"');
            }

            return null;
        }

        static void PrintTodos(string[] todos)
        {
            bool hasTasks = false;
            int number = 1;

            for (int i = 0; i < todos.Length; i++)
            {
                if (!string.IsNullOrEmpty(todos[i]))
                {
                    Console.WriteLine($"{number}. {todos[i]}");
                    number++;
                    hasTasks = true;
                }
            }

            if (!hasTasks)
            {
                Console.WriteLine("Список задач пуст.");
            }
        }

        static void PrintHelp()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("  help                 - выводит список всех доступных команд с кратким описанием");
            Console.WriteLine("  profile              - выводит данные пользователя в формате: <Имя> <Фамилия>, <Год рождения>");
            Console.WriteLine("  add \"текст задачи\"   - добавляет новую задачу в список");
            Console.WriteLine("  view                 - выводит все непустые задачи из массива");
            Console.WriteLine("  exit                 - завершает цикл и останавливает выполнение программы");
        }
    }
}