using System;

namespace TodoList
{
    class Program
    {
        // тут все const
        private const int InitialCapacity = 2;
        private const int GrowthFactor = 2;
        private const string StatusDoneText = "Done";
        private const string StatusNotDoneText = "Womp Womp";
        private const string DateFormat = "dd.MM.yyyy HH:mm";
        private const int PreviewLength = 30;
        private const string MultilineTerminator = "!end";

        // данные на уровень класса для доступа из методов
        private static string[] todos = new string[InitialCapacity];
        private static bool[] statuses = new bool[InitialCapacity];
        private static DateTime[] dates = new DateTime[InitialCapacity];
        private static int taskCount = 0;

        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнили Гарибов и Свирид");

            Console.WriteLine("Введите имя:");
            string firstName = Console.ReadLine();

            Console.WriteLine("Введите фамилию:");
            string lastName = Console.ReadLine();

            Console.WriteLine("Введите год рождения:");
            string birthYearInput = Console.ReadLine();
            if (!int.TryParse(birthYearInput, out int birthYear))
            {
                Console.WriteLine("Некорректный год рождения. Используем 2000.");
                birthYear = 2000;
            }

            int age = DateTime.Now.Year - birthYear;
            Console.WriteLine($"Добавлен новый пользователь {firstName} {lastName}, возраст - {age}");

            RunCommandLoop(firstName ?? string.Empty, lastName ?? string.Empty, birthYear);
        }

        private static void RunCommandLoop(string firstName, string lastName, int birthYear)
        {
            while (true)
            {
                Console.WriteLine();
                Console.Write("Введите команду (help — список команд): ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Пустая команда. Введите 'help' для списка команд.");
                    continue;
                }

                string[] commandParts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                string command = commandParts[0].ToLower();
                string arguments = commandParts.Length > 1 ? commandParts[1].Trim() : string.Empty;

                switch (command)
                {
                    case "help":
                        PrintHelp();
                        break;
                    case "profile":
                        PrintProfile(firstName, lastName, birthYear);
                        break;
                    case "add":
                        AddTask(arguments);
                        break;
                    case "view":
                        ViewTasks(arguments);
                        break;
                    case "read":
                        ReadTask(arguments);
                        break;
                    case "done":
                        MarkTaskAsDone(arguments);
                        break;
                    case "delete":
                        DeleteTask(arguments);
                        break;
                    case "update":
                        UpdateTask(arguments);
                        break;
                    case "exit":
                        Console.WriteLine("Выход из программы. До свидания!");
                        return;
                    default:
                        Console.WriteLine($"Неизвестная команда: '{command}'. Введите 'help'.");
                        break;
                }
            }
        }

        // пасер флагов

        /// <summary>
    
        private static void ParseFlags(
            string arguments,
            out HashSet<string> flags,
            out string rest)
        {
            flags = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            rest = string.Empty;

            if (string.IsNullOrWhiteSpace(arguments))
                return;

            // тут разделяем аргументы
            var restBuilder = new StringBuilder();
            string[] tokens = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < tokens.Length; i++)
            {
                string token = tokens[i];

                if (token.StartsWith("--") && token.Length > 2)
                {
                    string name = token.Substring(2).ToLower();
                    flags.Add(NormalizeLongFlag(name));
                }
                else if (token.StartsWith("-") && token.Length > 1 && !char.IsDigit(token[1]))
                {
                    // короткие флаги, возможно комбинированные
                    for (int j = 1; j < token.Length; j++)
                    {
                        char c = char.ToLower(token[j]);
                        string mapped = MapShortFlag(c);
                        if (mapped != null)
                            flags.Add(mapped);
                    }
                }
                else
                {
                    // остаток
                    if (restBuilder.Length > 0) restBuilder.Append(' ');
                    restBuilder.Append(token);
                }
            }

            rest = restBuilder.ToString().Trim().Trim('"');
        }

        private static string NormalizeLongFlag(string name)
        {
            return name switch
            {
                "multiline" or "multi-line" => "multiline",
                "index" => "index",
                "status" => "status",
                "update-date" => "update-date",
                "all" => "all",
                _ => name
            };
        }

        private static string MapShortFlag(char c)
        {
            return c switch
            {
                'm' => "multiline",
                'i' => "index",
                's' => "status",
                'd' => "update-date",
                'a' => "all",
                _ => null
            };
        }

        // add

        private static void AddTask(string arguments)
        {
            ParseFlags(arguments, out HashSet<string> flags, out string rest);

            if (flags.Contains("multiline"))
            {
                AddTaskMultiline();
                return;
            }

            string taskText = rest.Trim('"');
            if (string.IsNullOrWhiteSpace(taskText))
            {
                Console.WriteLine("Формат: add \"текст задачи\" или add --multiline.");
                Console.WriteLine("Текст не может быть пустым.");
                return;
            }

            SaveTask(taskText);
            Console.WriteLine($"Задача добавлена: \"{taskText}\"");
        }

        private static void AddTaskMultiline()
        {
            Console.WriteLine("Многострочный режим. Введите строки задачи.");
            Console.WriteLine($"Для завершения введите '{MultilineTerminator}':");

            var lines = new List<string>();
            while (true)
            {
                Console.Write("> ");
                string line = Console.ReadLine();

                if (line == null || line.Trim() == MultilineTerminator)
                    break;

                lines.Add(line);
            }

            if (lines.Count == 0)
            {
                Console.WriteLine("Задача не добавлена: не введено ни одной строки.");
                return;
            }

            string taskText = string.Join("\n", lines);
            SaveTask(taskText);
            Console.WriteLine($"Многострочная задача добавлена ({lines.Count} стр.).");
        }

        private static void SaveTask(string taskText)
        {
            if (taskCount >= todos.Length)
                ExpandArrays();

            todos[taskCount] = taskText;
            statuses[taskCount] = false;
            dates[taskCount] = DateTime.Now;
            taskCount++;
        }

        // view

        private static void ViewTasks(string arguments)
        {
            ParseFlags(arguments, out HashSet<string> flags, out _);

            bool showAll = flags.Contains("all");
            bool showIndex = showAll || flags.Contains("index");
            bool showStatus = showAll || flags.Contains("status");
            bool showDate = showAll || flags.Contains("update-date");

            if (taskCount == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            // заголовки
            var headers = new List<string>();
            if (showIndex) headers.Add("#");
            headers.Add("Текст задачи");
            if (showStatus) headers.Add("Статус");
            if (showDate) headers.Add("Изменено");

            // строки
            var rows = new List<string[]>();
            for (int i = 0; i < taskCount; i++)
            {
                var cells = new List<string>();
                if (showIndex) cells.Add((i + 1).ToString());
                cells.Add(Truncate(GetFirstLine(todos[i]), PreviewLength));
                if (showStatus) cells.Add(statuses[i] ? StatusDoneText : StatusNotDoneText);
                if (showDate) cells.Add(dates[i].ToString(DateFormat));
                rows.Add(cells.ToArray());
            }

            // ширина колонок
            int[] widths = new int[headers.Count];
            for (int c = 0; c < headers.Count; c++)
            {
                widths[c] = headers[c].Length;
                foreach (var row in rows)
                    widths[c] = Math.Max(widths[c], row[c].Length);
            }

            PrintTableRow(headers.ToArray(), widths);
            PrintSeparator(widths);
            foreach (var row in rows)
                PrintTableRow(row, widths);
        }

        private static string GetFirstLine(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            int idx = text.IndexOf('\n');
            return idx >= 0 ? text.Substring(0, idx) : text;
        }

        private static string Truncate(string text, int max)
        {
            if (string.IsNullOrEmpty(text) || text.Length <= max) return text ?? string.Empty;
            return text.Substring(0, max) + "...";
        }

        private static void PrintTableRow(string[] cells, int[] widths)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < cells.Length; i++)
            {
                if (i > 0) sb.Append(" | ");
                sb.Append(cells[i].PadRight(widths[i]));
            }
            Console.WriteLine(sb.ToString());
        }

        private static void PrintSeparator(int[] widths)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < widths.Length; i++)
            {
                if (i > 0) sb.Append("-+-");
                sb.Append(new string('-', widths[i]));
            }
            Console.WriteLine(sb.ToString());
        }

        // ===== READ (Коммит 3) =====

        private static void ReadTask(string arguments)
        {
            if (!TryParseTaskIndex(arguments, out int index))
            {
                Console.WriteLine("Ошибка: укажите корректный номер задачи. Формат: read <индекс>");
                return;
            }

            Console.WriteLine("--- Задача №" + (index + 1) + " ---");
            Console.WriteLine(todos[index]);
            Console.WriteLine("---");
            Console.WriteLine("Статус: " + (statuses[index] ? "выполнена" : "не выполнена"));
            Console.WriteLine("Дата последнего изменения: " + dates[index].ToString(DateFormat));
        }

        // help

        private static void PrintHelp()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("  help — список всех команд");
            Console.WriteLine("  profile — данные пользователя");
            Console.WriteLine("  add \"текст\" — добавить задачу");
            Console.WriteLine("  add --multiline | -m — многострочный ввод (завершить: !end)");
            Console.WriteLine("  view [-i] [-s] [-d] [-a] — показать задачи");
            Console.WriteLine("     -i / --index       — показать индекс");
            Console.WriteLine("     -s / --status      — показать статус");
            Console.WriteLine("     -d / --update-date — показать дату изменения");
            Console.WriteLine("     -a / --all         — показать всё сразу");
            Console.WriteLine("     Короткие флаги можно комбинировать: view -isd");
            Console.WriteLine("  read <индекс> — полный текст задачи, статус и дата");
            Console.WriteLine("  done <индекс> — отметить выполненной");
            Console.WriteLine("  delete <индекс> — удалить задачу");
            Console.WriteLine("  update <индекс> \"новый текст\" — изменить текст");
            Console.WriteLine("  exit — завершить программу");
        }

        // прочее

        private static void PrintProfile(string firstName, string lastName, int birthYear)
        {
            Console.WriteLine($"{firstName} {lastName}, {birthYear}");
        }

        private static void MarkTaskAsDone(string arguments)
        {
            if (!TryParseTaskIndex(arguments, out int index))
            {
                Console.WriteLine("Ошибка: укажите корректный номер задачи. Формат: done <индекс>");
                return;
            }

            statuses[index] = true;
            dates[index] = DateTime.Now;
            Console.WriteLine($"Задача №{index + 1} отмечена как выполненная.");
        }

        private static void DeleteTask(string arguments)
        {
            if (!TryParseTaskIndex(arguments, out int index))
            {
                Console.WriteLine("Ошибка: укажите корректный номер задачи. Формат: delete <индекс>");
                return;
            }

            string deletedTaskText = todos[index];

            for (int i = index; i < taskCount - 1; i++)
            {
                todos[i] = todos[i + 1];
                statuses[i] = statuses[i + 1];
                dates[i] = dates[i + 1];
            }

            taskCount--;
            todos[taskCount] = null;
            statuses[taskCount] = false;
            dates[taskCount] = default;

            Console.WriteLine($"Задача \"{deletedTaskText}\" удалена.");
        }

        private static void UpdateTask(string arguments)
        {
            if (string.IsNullOrWhiteSpace(arguments))
            {
                Console.WriteLine("Формат: update <индекс> \"новый текст задачи\"");
                return;
            }

            string[] updateParts = arguments.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            if (updateParts.Length < 2 || !TryParseTaskIndex(updateParts[0], out int index))
            {
                Console.WriteLine("Формат: update <индекс> \"новый текст задачи\"");
                return;
            }

            string newText = updateParts[1].Trim().Trim('"');
            if (string.IsNullOrWhiteSpace(newText))
            {
                Console.WriteLine("Новый текст задачи не может быть пустым.");
                return;
            }

            todos[index] = newText;
            dates[index] = DateTime.Now;
            Console.WriteLine($"Задача №{index + 1} обновлена.");
        }

        private static void ExpandArrays()
        {
            int newCapacity = todos.Length * GrowthFactor;

            string[] newTodos = new string[newCapacity];
            bool[] newStatuses = new bool[newCapacity];
            DateTime[] newDates = new DateTime[newCapacity];

            for (int i = 0; i < todos.Length; i++)
             {
                newTodos[i] = todos[i];
                newStatuses[i] = statuses[i];
                newDates[i] = dates[i];
            }

            todos = newTodos;
            statuses = newStatuses;
            dates = newDates;

            Console.WriteLine($"[Расширение массивов до {newCapacity} элементов]");
        }

        private static bool TryParseTaskIndex(string input, out int index)
        {
            index = -1;
            if (int.TryParse(input, out int userNumber) && userNumber >= 1 && userNumber <= taskCount)
            {
                index = userNumber - 1;
                return true;
            }
            return false;
        }
    }
}