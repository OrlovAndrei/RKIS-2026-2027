
using System;
using System.Text;

namespace TodoListApp
{
    class Program
    {
        const int InitialTodoCapacity = 2;
        const int ArrayGrowthFactor = 2;
        const int MaxTextLength = 30;

        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнили Иванов и Петров");

            Console.Write("Введите имя: ");
            string? firstName = Console.ReadLine();

            if (firstName == null)
                return;

            Console.Write("Введите фамилию: ");
            string? lastName = Console.ReadLine();

            if (lastName == null)
                return;

            int birthYear;

            while (true)
            {
                Console.Write("Введите год рождения: ");
                string? input = Console.ReadLine();

                if (input == null)
                    return;

                if (int.TryParse(input, out birthYear))
                    break;

                Console.WriteLine("Ошибка! Введите целое число.");
            }

            int age = DateTime.Now.Year - birthYear;

            Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");

            string[] todos = new string[InitialTodoCapacity];
            bool[] statuses = new bool[InitialTodoCapacity];
            DateTime[] dates = new DateTime[InitialTodoCapacity];

            int todoCount = 0;

            while (true)
            {
                Console.Write("Введите команду: ");
                string? command = Console.ReadLine();

                if (command == null)
                    break;

                if (string.IsNullOrWhiteSpace(command))
                    continue;

                command = command.Trim();

                string[] parts = SplitCommand(command);

                if (parts.Length == 0)
                    continue;

                string commandName = parts[0];

                if (commandName == "help")
                    ShowHelp();

                else if (commandName == "profile")
                    ShowProfile(firstName, lastName, birthYear);

                else if (commandName == "add")
                    AddTodo(command, ref todos, ref statuses, ref dates, ref todoCount);

                else if (commandName == "view")
                    ViewTodos(command, todos, statuses, dates, todoCount);

                else if (commandName == "done")
                    DoneTodo(command, statuses, dates, todoCount);

                else if (commandName == "delete")
                    DeleteTodo(command, todos, statuses, dates, ref todoCount);

                else if (commandName == "update")
                    UpdateTodo(command, todos, dates, todoCount);

                else if (commandName == "read")
                    ReadTodo(command, todos, statuses, dates, todoCount);

                else if (commandName == "exit")
                {
                    Exit();
                    break;
                }
                else
                {
                    Console.WriteLine("Неизвестная команда. Введите help");
                }
            }
        }

        static string[] SplitCommand(string command)
        {
            return command.Split(
                new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);
        }

        static bool HasFlag(string command, string longFlag, char shortFlag)
        {
            string[] parts = SplitCommand(command);

            for (int i = 1; i < parts.Length; i++)
            {
                string part = parts[i];

                if (!part.StartsWith("-"))
                    break;

                if (part == longFlag)
                    return true;

                if (part.StartsWith("-") &&
                    !part.StartsWith("--"))
                {
                    if (part.Substring(1).Contains(shortFlag))
                        return true;
                }
            }

            return false;
        }

        static void ShowHelp()
        {
            Console.WriteLine("Список доступных команд:");
            Console.WriteLine("help - список команд");
            Console.WriteLine("profile - информация о пользователе");
            Console.WriteLine("add \"текст\" - добавить задачу");
            Console.WriteLine("add --multiline или -m - многострочная задача");
            Console.WriteLine("!end - завершить многострочный ввод");
            Console.WriteLine("view - показать текст задач");

            Console.WriteLine("\nФлаги команды view:");
            Console.WriteLine("--index, -i - показать индекс");
            Console.WriteLine("--status, -s - показать статус");
            Console.WriteLine("--update-date, -d - показать дату изменения");
            Console.WriteLine("--all, -a - показать все данные");
            Console.WriteLine("Пример комбинации флагов: view -isd");

            Console.WriteLine("\nДругие команды:");
            Console.WriteLine("read <idx> - прочитать полный текст задачи");
            Console.WriteLine("done <idx> - отметить задачу выполненной");
            Console.WriteLine("delete <idx> - удалить задачу");
            Console.WriteLine("update <idx> \"new_text\" - изменить задачу");
            Console.WriteLine("exit - выйти из программы");
        }

        static void ShowProfile(string firstName, string lastName, int birthYear)
        {
            Console.WriteLine($"{firstName} {lastName}, {birthYear}");
        }

        static void AddTodo(string command, ref string[] todos,
            ref bool[] statuses, ref DateTime[] dates, ref int todoCount)
        {
            string text;

            if (HasFlag(command, "--multiline", 'm'))
            {
                StringBuilder builder = new StringBuilder();

                Console.WriteLine("Введите текст задачи. Для завершения введите !end");

                while (true)
                {
                    Console.Write("> ");
                    string? line = Console.ReadLine();

                    if (line == null)
                        return;

                    if (line == "!end")
                        break;

                    if (builder.Length > 0)
                        builder.Append('\n');

                    builder.Append(line);
                }

                text = builder.ToString();
            }
            else
            {
                string[] parts = command.Split('"');

                if (parts.Length < 3)
                {
                    Console.WriteLine("Введите текст задачи в кавычках");
                    return;
                }

                text = parts[1];
            }

            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("Текст задачи не может быть пустым");
                return;
            }

            if (todoCount == todos.Length)
            {
                IncreaseArray(ref todos, ref statuses, ref dates);
            }

            todos[todoCount] = text;
            statuses[todoCount] = false;
            dates[todoCount] = DateTime.Now;

            todoCount++;

            Console.WriteLine("Задача добавлена");
        }

        static void IncreaseArray(ref string[] todos,
            ref bool[] statuses, ref DateTime[] dates)
        {
            int newLength = todos.Length * ArrayGrowthFactor;

            string[] newTodos = new string[newLength];
            bool[] newStatuses = new bool[newLength];
            DateTime[] newDates = new DateTime[newLength];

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

        static void ViewTodos(string command, string[] todos,
            bool[] statuses, DateTime[] dates, int todoCount)
        {
            bool showAll = HasFlag(command, "--all", 'a');

            bool showIndex = showAll ||
                HasFlag(command, "--index", 'i');

            bool showStatus = showAll ||
                HasFlag(command, "--status", 's');

            bool showDate = showAll ||
                HasFlag(command, "--update-date", 'd');

            if (showIndex)
                Console.Write($"{"Индекс",-8}");

            Console.Write($"{"Текст задачи",-35}");

            if (showStatus)
                Console.Write($"{"Статус",-15}");

            if (showDate)
                Console.Write($"{"Дата изменения",-20}");

            Console.WriteLine();

            for (int i = 0; i < todoCount; i++)
            {
                string text = (todos[i] ?? "")
                    .Replace('\n', ' ')
                    .Replace('\r', ' ');

                if (text.Length > MaxTextLength)
                    text = text.Substring(0, MaxTextLength) + "...";

                string status = statuses[i]
                    ? "Сделано" : "Не сделано";

                if (showIndex)
                    Console.Write($"{i + 1,-8}");

                Console.Write($"{text,-35}");

                if (showStatus)
                    Console.Write($"{status,-15}");

                if (showDate)
                    Console.Write($"{dates[i]:dd.MM.yyyy HH:mm}");

                Console.WriteLine();
            }
        }

        static void DoneTodo(string command, bool[] statuses,
            DateTime[] dates, int todoCount)
        {
            string[] parts = SplitCommand(command);

            if (parts.Length != 2 ||
                !int.TryParse(parts[1], out int index))
            {
                Console.WriteLine("Введите номер задачи");
                return;
            }

            if (index < 1 || index > todoCount)
            {
                Console.WriteLine("Задача не найдена");
                return;
            }

            index--;

            statuses[index] = true;
            dates[index] = DateTime.Now;

            Console.WriteLine("Задача выполнена");
        }

        static void DeleteTodo(string command, string[] todos,
            bool[] statuses, DateTime[] dates, ref int todoCount)
        {
            string[] parts = SplitCommand(command);

            if (parts.Length != 2 ||
                !int.TryParse(parts[1], out int index))
            {
                Console.WriteLine("Введите номер задачи");
                return;
            }

            if (index < 1 || index > todoCount)
            {
                Console.WriteLine("Задача не найдена");
                return;
            }

            index--;

            for (int i = index; i < todoCount - 1; i++)
            {
                todos[i] = todos[i + 1];
                statuses[i] = statuses[i + 1];
                dates[i] = dates[i + 1];
            }

            todoCount--;

            todos[todoCount] = "";
            statuses[todoCount] = false;
            dates[todoCount] = default;

            Console.WriteLine("Задача удалена");
        }

        static void UpdateTodo(string command, string[] todos,
            DateTime[] dates, int todoCount)
        {
            string[] parts = command.Split('"');

            if (parts.Length < 3)
            {
                Console.WriteLine("Введите новый текст задачи в кавычках");
                return;
            }

            string[] commandParts = SplitCommand(parts[0]);

            if (commandParts.Length != 2 ||
                !int.TryParse(commandParts[1], out int index))
            {
                Console.WriteLine("Введите номер задачи");
                return;
            }

            if (index < 1 || index > todoCount)
            {
                Console.WriteLine("Задача не найдена");
                return;
            }

            if (string.IsNullOrWhiteSpace(parts[1]))
            {
                Console.WriteLine("Текст задачи не может быть пустым");
                return;
            }

            index--;

            todos[index] = parts[1];
            dates[index] = DateTime.Now;

            Console.WriteLine("Задача обновлена");
        }

        static void ReadTodo(string command, string[] todos,
            bool[] statuses, DateTime[] dates, int todoCount)
        {
            string[] parts = SplitCommand(command);

            if (parts.Length != 2 ||
                !int.TryParse(parts[1], out int index))
            {
                Console.WriteLine("Введите номер задачи");
                return;
            }

            if (index < 1 || index > todoCount)
            {
                Console.WriteLine("Задача не найдена");
                return;
            }

            index--;

            string status = statuses[index]
                ? "Выполнена" : "Не выполнена";

            Console.WriteLine("Текст задачи:");
            Console.WriteLine(todos[index] ?? "");
            Console.WriteLine($"Статус: {status}");
            Console.WriteLine($"Дата изменения: {dates[index]:dd.MM.yyyy HH:mm}");
        }

        static void Exit()
        {
            Console.WriteLine("До свидания!");
        }
    }
}
