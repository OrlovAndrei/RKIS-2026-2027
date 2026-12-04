using System;
using System.Text;

namespace TodoListApp
{
    class Program                                                                                                                     
    {
        private const int InitialArraySize = 2;
        private const string DateFormat = "yyyy-MM-dd HH:mm";
        private const string CommandPrefix = "> ";

        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнили, Погиба и Гуляев!");
            
            string firstName = ReadUserInput("Введите свое имя: ");
            string lastName = ReadUserInput("Введите свою фамилию: ");
            int birthYear = ReadIntInput("Введите год рождения: ");
            int years = DateTime.Now.Year - birthYear;

            Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, лет - {years}.");

            string[] todos = new string[InitialArraySize];
            bool[] statuses = new bool[InitialArraySize];
            DateTime[] dates = new DateTime[InitialArraySize];
            int taskCount = 0;

            while (true)
            {
                Console.Write(CommandPrefix);
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    continue;

                string[] parts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                string command = parts[0].ToLower();
                string argument = parts.Length > 1 ? parts[1] : string.Empty;

                switch (command)
                {
                    case "help":
                        ShowHelp();
                        break;
                    case "profile":
                        ShowProfile(firstName, lastName, years);
                        break;
                    case "add":
                        AddTask(ref todos, ref statuses, ref dates, ref taskCount, argument);
                        break;
                    case "view":
                        ViewTasks(todos, statuses, dates, taskCount, argument);
                        break;
                    case "read":
                        ReadTask(todos, statuses, dates, taskCount, argument);
                        break;
                    case "done":
                        MarkTaskDone(ref statuses, ref dates, taskCount, argument);
                        break;
                    case "delete":
                        DeleteTask(ref todos, ref statuses, ref dates, ref taskCount, argument);
                        break;
                    case "update":
                        UpdateTask(ref todos, ref dates, taskCount, argument);
                        break;
                    case "exit":
                        Console.WriteLine("Выход из программы.");
                        return;
                    default:
                        Console.WriteLine("Неизвестная команда. Введите help для просмотра команд.");
                        break;
                }
            }
        }

        static string ReadUserInput(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine() ?? string.Empty;
        }

        static int ReadIntInput(string prompt)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (input != null && int.TryParse(input, out int result))
                return result;
            
            Console.WriteLine("Некорректный ввод. Попробуйте снова.");
            return ReadIntInput(prompt);
        }

        static void ShowHelp()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("  help                         - показать список команд.");
            Console.WriteLine("  profile                      - показать данные пользователя.");
            Console.WriteLine("  add \"текст\"                  - добавить однострочную задачу.");
            Console.WriteLine("  add --multiline (-m)         - добавить многострочную задачу (завершение: !end).");
            Console.WriteLine("  view [флаги]                 - показать таблицу задач (по умолчанию только текст).");
            Console.WriteLine("       --index, -i             - показать индекс задачи.");
            Console.WriteLine("       --status, -s            - показать статус задачи.");
            Console.WriteLine("       --update-date, -d       - показать дату последнего изменения.");
            Console.WriteLine("       --all, -a               - показать все данные одновременно.");
            Console.WriteLine("  read <индекс>                - показать полный текст задачи, статус и дату.");
            Console.WriteLine("  done <индекс>                - отметить задачу выполненной.");
            Console.WriteLine("  delete <индекс>              - удалить задачу.");
            Console.WriteLine("  update <индекс> \"текст\"      - обновить текст задачи.");
            Console.WriteLine("  exit                         - выйти из программы.");
        }

        static void ShowProfile(string firstName, string lastName, int years)
        {
            Console.WriteLine($"{firstName} {lastName}, {years}.");
        }

        static void ResizeArrays(ref string[] todos, ref bool[] statuses, ref DateTime[] dates)
        {
            int newSize = todos.Length * 2;
            
            Array.Resize(ref todos, newSize);
            Array.Resize(ref statuses, newSize);
            Array.Resize(ref dates, newSize);
        }

        static void AddTask(ref string[] todos, ref bool[] statuses, ref DateTime[] dates, ref int taskCount, string argument)
        {
            argument ??= string.Empty;
            string trimmedArg = argument.Trim();
            string taskText;

            if (trimmedArg.Equals("--multiline", StringComparison.OrdinalIgnoreCase) ||
                trimmedArg.Equals("--multi-line", StringComparison.OrdinalIgnoreCase) ||
                trimmedArg.Equals("-m", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Введите текст задачи построчно (для завершения введите !end):");
                var sb = new StringBuilder();

                while (true)
                {
                    Console.Write(CommandPrefix);
                    string line = Console.ReadLine();
                    if (line == null || line.Trim() == "!end")
                        break;

                    if (sb.Length > 0)
                        sb.Append('\n');
                    sb.Append(line);
                }

                taskText = sb.ToString();
                if (string.IsNullOrWhiteSpace(taskText))
                {
                    Console.WriteLine("Задача не добавлена: текст пустой.");
                    return;
                }
            }
            else
            {
                taskText = trimmedArg.Replace("\"", "").Trim();
                if (string.IsNullOrWhiteSpace(taskText))
                {
                    Console.WriteLine("Укажите текст задачи: add \"текст\" или add --multiline");
                    return;
                }
            }

            if (taskCount == todos.Length)
            {
                ResizeArrays(ref todos, ref statuses, ref dates);
            }

            todos[taskCount] = taskText;
            statuses[taskCount] = false;
            dates[taskCount] = DateTime.Now;
            taskCount++;

            Console.WriteLine($"Задача добавлена: {taskText}");
        }

        static void ViewTasks(string[] todos, bool[] statuses, DateTime[] dates, int taskCount, string argument)
        {
            argument ??= string.Empty;

            bool showIndex = false;
            bool showStatus = false;
            bool showDate = false;

            string[] tokens = argument.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (string token in tokens)
            {
                if (token.StartsWith("--"))
                {
                    switch (token.ToLower())
                    {
                        case "--index":
                            showIndex = true;
                            break;
                        case "--status":
                            showStatus = true;
                            break;
                        case "--update-date":
                            showDate = true;
                            break;
                        case "--all":
                            showIndex = true;
                            showStatus = true;
                            showDate = true;
                            break;
                        default:
                            Console.WriteLine($"Неизвестный флаг: {token}");
                            return;
                    }
                }
                else if (token.StartsWith("-") && token.Length > 1)
                {
                    for (int c = 1; c < token.Length; c++)
                    {
                        switch (char.ToLower(token[c]))
                        {
                            case 'i':
                                showIndex = true;
                                break;
                            case 's':
                                showStatus = true;
                                break;
                            case 'd':
                                showDate = true;
                                break;
                            case 'a':
                                showIndex = true;
                                showStatus = true;
                                showDate = true;
                                break;
                            default:
                                Console.WriteLine($"Неизвестный флаг: -{token[c]}");
                                return;
                        }
                    }
                }
                else
                {
                    Console.WriteLine($"Некорректный параметр команды view: {token}");
                    return;
                }
            }

            if (taskCount == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            string[] previews = new string[taskCount];
            int taskColWidth = "Задача".Length;
            for (int i = 0; i < taskCount; i++)
            {
                string raw = (todos[i] ?? string.Empty).Replace("\r\n", " ").Replace("\n", " ");
                previews[i] = raw.Length > 30 ? raw.Substring(0, 30) + "..." : raw;
                if (previews[i].Length > taskColWidth)
                    taskColWidth = previews[i].Length;
            }

            int indexColWidth = Math.Max("Индекс".Length, taskCount.ToString().Length);
            int statusColWidth = "не выполнена".Length;
            int dateColWidth = Math.Max("Дата изменения".Length, DateFormat.Length);

            var header = new StringBuilder("|");
            var separator = new StringBuilder("|");

            if (showIndex)
            {
                header.Append($" {"Индекс".PadRight(indexColWidth)} |");
                separator.Append(new string('-', indexColWidth + 2)).Append('|');
            }

            header.Append($" {"Задача".PadRight(taskColWidth)} |");
            separator.Append(new string('-', taskColWidth + 2)).Append('|');

            if (showStatus)
            {
                header.Append($" {"Статус".PadRight(statusColWidth)} |");
                separator.Append(new string('-', statusColWidth + 2)).Append('|');
            }

            if (showDate)
            {
                header.Append($" {"Дата изменения".PadRight(dateColWidth)} |");
                separator.Append(new string('-', dateColWidth + 2)).Append('|');
            }

            Console.WriteLine(header.ToString());
            Console.WriteLine(separator.ToString());

            for (int i = 0; i < taskCount; i++)
            {
                var row = new StringBuilder("|");
                if (showIndex)
                {
                    row.Append($" {(i + 1).ToString().PadRight(indexColWidth)} |");
                }

                row.Append($" {previews[i].PadRight(taskColWidth)} |");

                if (showStatus)
                {
                    string status = statuses[i] ? "выполнена" : "не выполнена";
                    row.Append($" {status.PadRight(statusColWidth)} |");
                }

                if (showDate)
                {
                    string dateStr = dates[i].ToString(DateFormat);
                    row.Append($" {dateStr.PadRight(dateColWidth)} |");
                }

                Console.WriteLine(row.ToString());
            }
        }

        static void ReadTask(string[] todos, bool[] statuses, DateTime[] dates, int taskCount, string argument)
        {
            argument ??= string.Empty;
            if (!int.TryParse(argument.Trim(), out int index) || index < 1 || index > taskCount)
            {
                Console.WriteLine("Укажите корректный индекс задачи: read <индекс>");
                return;
            }

            int arrayIndex = index - 1;
            string status = statuses[arrayIndex] ? "выполнена" : "не выполнена";
            string text = todos[arrayIndex] ?? string.Empty;

            Console.WriteLine($"Задача #{index}:");
            Console.WriteLine(text);
            Console.WriteLine($"Статус: {status}");
            Console.WriteLine($"Дата последнего изменения: {dates[arrayIndex].ToString(DateFormat)}");
        }

        static void MarkTaskDone(ref bool[] statuses, ref DateTime[] dates, int taskCount, string argument)
        {
            argument ??= string.Empty;
            if (!int.TryParse(argument.Trim(), out int index) || index < 1 || index > taskCount)
            {
                Console.WriteLine("Укажите корректный индекс задачи.");
                return;
            }

            int arrayIndex = index - 1;
            statuses[arrayIndex] = true;
            dates[arrayIndex] = DateTime.Now;
            Console.WriteLine($"Задача {index} отмечена как выполненная.");
        }

        static void DeleteTask(ref string[] todos, ref bool[] statuses, ref DateTime[] dates, ref int taskCount, string argument)
        {
            argument ??= string.Empty;
            if (!int.TryParse(argument.Trim(), out int index) || index < 1 || index > taskCount)
            {
                Console.WriteLine("Укажите корректный индекс задачи.");
                return;
            }

            int arrayIndex = index - 1;

            for (int i = arrayIndex; i < taskCount - 1; i++)
            {
                todos[i] = todos[i + 1];
                statuses[i] = statuses[i + 1];
                dates[i] = dates[i + 1];
            }

            todos[taskCount - 1] = null;
            statuses[taskCount - 1] = false;
            dates[taskCount - 1] = default;

            taskCount--;
            Console.WriteLine($"Задача {index} удалена.");
        }

        static void UpdateTask(ref string[] todos, ref DateTime[] dates, int taskCount, string argument)
        {
            argument ??= string.Empty;
            string[] updateArgs = argument.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);

            if (updateArgs.Length < 2 || !int.TryParse(updateArgs[0], out int index) || index < 1 || index > taskCount)
            {
                Console.WriteLine("Использование: update <индекс> \"новый текст\"");
                return;
            }

            string newText = updateArgs[1].Replace("\"", "").Trim();
            if (string.IsNullOrWhiteSpace(newText))
            {
                Console.WriteLine("Новый текст не может быть пустым.");
                return;
            }

            int arrayIndex = index - 1;
            todos[arrayIndex] = newText;
            dates[arrayIndex] = DateTime.Now;

            Console.WriteLine($"Задача {index} обновлена.");
        }
    }
}