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
            bool[] statuses = new bool[InitialTaskCapacity];
            DateTime[] dates = new DateTime[InitialTaskCapacity];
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
                        AddTask(arguments, ref todos, ref statuses, ref dates, ref todoCount);
                        break;

                    case "view":
                        ViewTasks(todos, statuses, dates, todoCount);
                        break;

                    case "done":
                        DoneTask(arguments, statuses, dates, todoCount);
                        break;

                    case "delete":
                        DeleteTask(arguments, todos, statuses, dates, ref todoCount);
                        break;

                    case "update":
                        UpdateTask(arguments, todos, dates, todoCount);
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
            Console.WriteLine("done     — отметить задачу выполненной");
            Console.WriteLine("delete   — удалить задачу");
            Console.WriteLine("update   — изменить текст задачи");
            Console.WriteLine("exit     — завершить программу");
        }

        static void ShowProfile(string name, string surname, int birthYear)
        {
            Console.WriteLine($"{name} {surname}, {birthYear}");
        }

        static void AddTask(
            string taskText,
            ref string[] todos,
            ref bool[] statuses,
            ref DateTime[] dates,
            ref int todoCount)
        {
            if 
            (string.IsNullOrWhiteSpace(taskText))
            {
        Console.WriteLine("Использование: add \"текст задачи\"");
                return;
            }

            taskText = taskText.Trim('"');

            if (todoCount >= todos.Length)
            {
                ExpandTodos(ref todos, ref statuses, ref dates);
            }

            todos[todoCount] = taskText;
            statuses[todoCount] = false;
            dates[todoCount] = DateTime.Now;

            todoCount++;

        Console.WriteLine($"Задача \"{taskText}\" добавлена.");
        }

        static void ExpandTodos(
            ref string[] todos,
            ref bool[] statuses,
            ref DateTime[] dates)
        {
            int newLength = todos.Length * ArrayGrowthFactor;

            Array.Resize(ref todos, newLength);
            Array.Resize(ref statuses, newLength);
            Array.Resize(ref dates, newLength);

        Console.WriteLine($"Массивы расширены, новая длина: {newLength}");
        }

        static void DoneTask(
            string arguments,
            bool[] statuses,
            DateTime[] dates,
            int todoCount)
        {
            if (int.TryParse(arguments, out int index) &&
                index >= 0 && index < todoCount)
            {
                statuses[index] = true;
                dates[index] = DateTime.Now;

                Console.WriteLine("Задача выполнена");
            }
            else
            {
                Console.WriteLine("Неверный индекс задачи");
            }
        }

        static void DeleteTask(
            string arguments,
            string[] todos,
            bool[] statuses,
            DateTime[] dates,
            ref int todoCount)
        {
            if (!int.TryParse(arguments, out int index) ||
                index < 0 || index >= todoCount)
            {
                Console.WriteLine("Неверный индекс задачи");
                return;
            }

            for (int i = index; i < todoCount - 1; i++)
            {
                todos[i] = todos[i + 1];
                statuses[i] = statuses[i + 1];
                dates[i] = dates[i + 1];
            }

            todoCount--;

            todos[todoCount] = null;
            statuses[todoCount] = false;
            dates[todoCount] = default;

            Console.WriteLine("Задача удалена");
        }

        static void UpdateTask(
            string arguments,
            string[] todos,
            DateTime[] dates,
            int todoCount)
        {
            string[] parts = arguments.Split(new[] { ' ' }, 2);

            if (parts.Length < 2 ||
                !int.TryParse(parts[0], out int index) ||
                index < 0 || index >= todoCount)
            {
                Console.WriteLine("Использование: update индекс \"новый текст\"");
                return;
            }

            string newText = parts[1].Trim().Trim('"');

            if (string.IsNullOrWhiteSpace(newText))
            {
                Console.WriteLine("Текст задачи не должен быть пустым");
                return;
            }

            todos[index] = newText;
            dates[index] = DateTime.Now;

            Console.WriteLine("Задача обновлена");
        }

        static void ViewTasks(
            string[] todos,
            bool[] statuses,
            DateTime[] dates,
            int todoCount)
        {
            if (todoCount == 0)
            {
                Console.WriteLine("Задач пока нет.");
                return;
            }

            Console.WriteLine("Ваши задачи:");

            for (int i = 0; i < todoCount; i++)
            {
                string status = statuses[i] ? "Выполнена" : "Не выполнена";

                Console.WriteLine(
                    $"{i}. {todos[i]} | {status} | {dates[i]:dd.MM.yyyy HH:mm}");
            }
        }
    }
}