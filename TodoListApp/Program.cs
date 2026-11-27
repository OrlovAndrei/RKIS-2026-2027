using System;
using System.Collections.Generic;

namespace TodoListApp
{
    class Program
    {
        private const int InitialTodosCapacity = 2;

        private const string CommandExit = "exit";
        private const string CommandHelp = "help";
        private const string CommandProfile = "profile";
        private const string CommandAdd = "add ";
        private const string CommandView = "view";
        private const string CommandDone = "done ";
        private const string CommandDelete = "delete ";
        private const string CommandUpdate = "update ";
        private const string CommandRead = "read ";

        private const string UnknownCommandMessage = "Неизвестная команда. Введите help для списка команд.";
        private const string AddCommandFormatMessage = "Формат команды: add \"текст задачи\"";
        private const string EmptyListMessage = "Список задач пуст.";
        private const string HelpHintMessage = "Введите help для списка команд.";

        private static string[] todos = new string[InitialTodosCapacity];
        private static bool[] statuses = new bool[InitialTodosCapacity];
        private static DateTime[] dates = new DateTime[InitialTodosCapacity];
        private static int todosCount = 0;

        private static string firstName = string.Empty;
        private static string lastName = string.Empty;
        private static int birthYear;

        static void Main(string[] args)
        {
            PrintGreeting();
            ReadProfile();
            Console.WriteLine(HelpHintMessage);
            RunCommandLoop();
        }

        private static void PrintGreeting()
        {
            Console.WriteLine("TodoListApp");
            Console.WriteLine("Работу выполнили Левицкий и Лагай");
            Console.WriteLine();
        }

        private static void ReadProfile()
        {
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
        }

        private static void RunCommandLoop()
        {
            bool isRunning = true;
            while (isRunning)
            {
                Console.Write("> ");
                string input = (Console.ReadLine() ?? string.Empty).Trim();

                if (input.Length == 0)
                {
                    continue;
                }

                isRunning = HandleCommand(input);
            }
        }

        private static bool HandleCommand(string input)
        {
            if (input == CommandExit)
            {
                return false;
            }

            if (input == CommandHelp)
            {
                ShowHelp();
            }
            else if (input == CommandProfile)
            {
                ShowProfile();
            }
            else if (input.StartsWith(CommandAdd))
            {
                AddTodo(input.Substring(CommandAdd.Length));
            }
            else if (input == CommandView || input.StartsWith(CommandView + " "))
            {
                ShowTodos(input.Substring(CommandView.Length).Trim());
            }
            else if (input.StartsWith(CommandDone))
            {
                MarkTodoDone(input.Substring(CommandDone.Length));
            }
            else if (input.StartsWith(CommandDelete))
            {
                DeleteTodo(input.Substring(CommandDelete.Length));
            }
            else if (input.StartsWith(CommandUpdate))
            {
                UpdateTodo(input.Substring(CommandUpdate.Length));
            }
            else if (input.StartsWith(CommandRead))
            {
                ShowTodoDetails(input.Substring(CommandRead.Length));
            }
            else
            {
                Console.WriteLine(UnknownCommandMessage);
            }

            return true;
        }

        private static void ShowHelp()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("  help     - показать список команд");
            Console.WriteLine("  profile  - показать данные пользователя");
            Console.WriteLine("  add \"текст задачи\" - добавить новую задачу");
            Console.WriteLine("  add --multiline | -m - добавить многострочную задачу (ввод до !end)");
            Console.WriteLine("  view [--index|-i] [--status|-s] [--update-date|-d] [--all|-a] - показать задачи");
            Console.WriteLine("  read <индекс> - показать полный текст задачи, статус и дату");
            Console.WriteLine("  done <индекс> - отметить задачу выполненной");
            Console.WriteLine("  delete <индекс> - удалить задачу");
            Console.WriteLine("  update <индекс> \"новый текст\" - изменить текст задачи");
            Console.WriteLine("  exit     - завершить программу");
        }

        private static void ShowProfile()
        {
            Console.WriteLine($"{firstName} {lastName}, {birthYear}");
        }

        private static void AddTodo(string arguments)
        {
            string trimmedArguments = arguments.Trim();

            if (trimmedArguments == "--multiline" || trimmedArguments == "-m")
            {
                AddMultilineTodo();
                return;
            }

            string[] parts = arguments.Split('"', StringSplitOptions.RemoveEmptyEntries);
            string text = parts.Length > 0 ? parts[0].Trim() : string.Empty;

            if (text.Length == 0)
            {
                Console.WriteLine(AddCommandFormatMessage);
                return;
            }

            AddTodoText(text);
        }

        private static void AddMultilineTodo()
        {
            Console.WriteLine("Введите строки задачи. Для завершения введите !end.");

            List<string> lines = new List<string>();
            while (true)
            {
                Console.Write("> ");
                string line = Console.ReadLine() ?? string.Empty;

                if (line.Trim() == "!end")
                {
                    break;
                }

                lines.Add(line);
            }

            string text = string.Join("\n", lines).Trim();
            if (text.Length == 0)
            {
                Console.WriteLine("Текст задачи не может быть пустым.");
                return;
            }

            AddTodoText(text);
        }

        private static void AddTodoText(string text)
        {
            EnsureTodosCapacity();

            todos[todosCount] = text;
            statuses[todosCount] = false;
            dates[todosCount] = DateTime.Now;
            todosCount++;
            Console.WriteLine($"Задача добавлена: {text}");
        }

        private static void ShowTodos(string arguments)
        {
            if (todosCount == 0)
            {
                Console.WriteLine(EmptyListMessage);
                return;
            }

            bool showAll = HasFlag(arguments, "--all", 'a');
            bool showIndex = showAll || HasFlag(arguments, "--index", 'i');
            bool showStatus = showAll || HasFlag(arguments, "--status", 's');
            bool showDate = showAll || HasFlag(arguments, "--update-date", 'd');

            int indexWidth = Math.Max(2, (todosCount - 1).ToString().Length);
            const int textWidth = 33;
            const int statusWidth = 11;

            if (showIndex || showStatus || showDate)
            {
                List<string> header = new List<string>();
                if (showIndex) header.Add("№".PadRight(indexWidth));
                header.Add("Задача".PadRight(textWidth));
                if (showStatus) header.Add("Статус".PadRight(statusWidth));
                if (showDate) header.Add("Изменено");
                Console.WriteLine(string.Join(" | ", header));
            }

            for (int i = 0; i < todosCount; i++)
            {
                List<string> columns = new List<string>();

                if (showIndex)
                {
                    columns.Add(i.ToString().PadRight(indexWidth));
                }

                columns.Add(FormatShortText(todos[i]).PadRight(textWidth));

                if (showStatus)
                {
                    string statusText = statuses[i] ? "сделано" : "не сделано";
                    columns.Add(statusText.PadRight(statusWidth));
                }

                if (showDate)
                {
                    columns.Add(dates[i].ToString("dd.MM.yyyy HH:mm"));
                }

                Console.WriteLine(string.Join(" | ", columns).TrimEnd());
            }
        }

        private static bool HasFlag(string arguments, string longName, char shortName)
        {            string[] tokens = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (string token in tokens)
            {
                if (token == longName)
                {
                    return true;
                }

                if (token.StartsWith("-") && !token.StartsWith("--") && token.Contains(shortName))
                {
                    return true;
                }
            }

            return false;
        }

        private static string FormatShortText(string text)
        {
            string singleLine = text.Replace("\r", " ").Replace("\n", " ");
            return singleLine.Length > 30 ? singleLine.Substring(0, 30) + "..." : singleLine;
        }

        private static void ShowTodoDetails(string arguments)
        {
            if (!TryParseIndex(arguments, out int index))
            {
                return;
            }

            string statusText = statuses[index] ? "выполнена" : "не выполнена";
            Console.WriteLine($"Задача {index}");
            Console.WriteLine("Текст:");
            Console.WriteLine(todos[index]);
            Console.WriteLine($"Статус: {statusText}");
            Console.WriteLine($"Дата: {dates[index]:dd.MM.yyyy HH:mm}");
        }

        private static void MarkTodoDone(string arguments)
        {
            if (!TryParseIndex(arguments, out int index))
            {
                return;
            }

            statuses[index] = true;
            dates[index] = DateTime.Now;
            Console.WriteLine($"Задача {index} отмечена выполненной.");
        }

        private static void DeleteTodo(string arguments)
        {
            if (!TryParseIndex(arguments, out int index))
            {
                return;
            }

            for (int i = index; i < todosCount - 1; i++)
            {
                todos[i] = todos[i + 1];
                statuses[i] = statuses[i + 1];
                dates[i] = dates[i + 1];
            }

            todosCount--;
            todos[todosCount] = string.Empty;
            statuses[todosCount] = false;
            dates[todosCount] = default;
            Console.WriteLine($"Задача {index} удалена.");
        }

        private static void UpdateTodo(string arguments)
        {
            string[] parts = arguments.Split('"', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2)
            {
                Console.WriteLine("Формат команды: update <индекс> \"новый текст\"");
                return;
            }

            if (!TryParseIndex(parts[0], out int index))
            {
                return;
            }

            string text = parts[1].Trim();
            if (text.Length == 0)
            {
                Console.WriteLine("Текст задачи не может быть пустым.");
                return;
            }

            todos[index] = text;
            dates[index] = DateTime.Now;
            Console.WriteLine($"Задача {index} обновлена: {text}");
        }

        private static bool TryParseIndex(string rawIndex, out int index)
        {            if (!int.TryParse(rawIndex.Trim(), out index) || index < 0 || index >= todosCount)
            {
                Console.WriteLine("Некорректный индекс задачи.");
                index = -1;
                return false;
            }

            return true;
        }

        private static void EnsureTodosCapacity()
        {
            if (todosCount < todos.Length)
            {
                return;
            }

            GrowTodosArray();
        }

        private static void GrowTodosArray()
        {
            string[] newTodos = new string[todos.Length * 2];
            bool[] newStatuses = new bool[statuses.Length * 2];
            DateTime[] newDates = new DateTime[dates.Length * 2];

            for (int i = 0; i < todosCount; i++)
            {
                newTodos[i] = todos[i];
                newStatuses[i] = statuses[i];
                newDates[i] = dates[i];
            }

            todos = newTodos;
            statuses = newStatuses;
            dates = newDates;
        }
    }
}
