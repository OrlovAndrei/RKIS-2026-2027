using System.Text;

namespace TodoListApp
{
    internal class Program
    {
        const int StartSize = 2;
        const int SizeMultiplier = 2;
        const char Separator = ' ';
        const char Quote = '"';

        static string[] todos = new string[StartSize];
        static bool[] statuses = new bool[StartSize];
        static DateTime[] dates = new DateTime[StartSize];
        static int todoCount;

        const int InvalidIndex = -1;

        const int PreviewLength = 30;

        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Работу выполнили Сатыров и Гапченко");

            string? firstName = ReadName("Введите имя: ");
            string? lastName = ReadName("Введите фамилию: ");
            if (firstName == null || lastName == null)
                return;

            int birthYear;
            while (true)
            {
                Console.Write("Введите год рождения: ");
                string? input = Console.ReadLine();
                if (input == null)
                    return;
                if (int.TryParse(input, out birthYear) && birthYear > 0 && birthYear <= DateTime.Now.Year)
                    break;

                Console.WriteLine("Неверный год рождения.");
            }

            int age = DateTime.Now.Year - birthYear;

            Console.WriteLine("Добавлен пользователь " + firstName + " " + lastName + ", возраст - " + age);

            while (true)
            {
                Console.Write("> ");
                var input = Console.ReadLine()?.Trim();
                if (input == null || IsExitCommand(input))
                    break;

                if (input == "")
                    continue;

                string[] command = input.Split(Separator, 2);
                string arguments = command.Length == 2 ? command[1].Trim() : "";
                switch (command[0])
                {
                    case "help":
                        ShowHelp();
                        break;
                    case "profile":
                        ShowProfile(firstName, lastName, birthYear);
                        break;
                    case "add":
                        AddTodo(arguments);
                        break;
                    case "view":
                        ViewTodos(arguments);
                        break;
                    case "done":
                        MarkDone(arguments);
                        break;
                    case "delete":
                        DeleteTodo(arguments);
                        break;
                    case "update":
                        UpdateTodo(arguments);
                        break;
                    case "read":
                        ReadTodo(arguments);
                        break;
                    default:
                        Console.WriteLine("Неизвестная команда. Введите help.");
                        break;
                }
            }
        }

        static void ExpandArrays()
        {
            int size = todos.Length * SizeMultiplier;
            var newTodos = new string[size];
            var newStatuses = new bool[size];
            var newDates = new DateTime[size];

            for (int i = 0; i < todoCount; i++)
            {
                newTodos[i] = todos[i];
                newStatuses[i] = statuses[i];
                newDates[i] = dates[i];
            }

            todos = newTodos;
            statuses = newStatuses;
            dates = newDates;
        }

        static void ShowHelp()
        {
            Console.WriteLine("help - список команд");
            Console.WriteLine("profile - данные пользователя");
            Console.WriteLine("add \"текст задачи\" - добавить задачу");
            Console.WriteLine("add --multiline (-m) - вводить строки до !end");
            Console.WriteLine("view - показать тексты задач. Флаги можно объединять, например view -is");
            Console.WriteLine("  --index (-i) - индекс, --status (-s) - статус");
            Console.WriteLine("  --update-date (-d) - дата изменения, --all (-a) - все поля");
            Console.WriteLine("Индексы начинаются с 0.");
            Console.WriteLine("done <idx> - отметить выполнение");
            Console.WriteLine("delete <idx> - удалить задачу");
            Console.WriteLine("update <idx> \"текст\" - изменить задачу");
            Console.WriteLine("read <idx> - показать задачу полностью");
            Console.WriteLine("exit - выйти");
        }

        static void ShowProfile(string firstName, string lastName, int birthYear)
        {
            Console.WriteLine(firstName + " " + lastName + ", " + birthYear);
        }

        static void AddTodo(string input)
        {
            string text = GetFlags(input) == "m" ? ReadMultiline() : GetText(input);
            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("Формат: add \"текст задачи\"");
                return;
            }

            if (todoCount == todos.Length)
                ExpandArrays();

            todos[todoCount] = text;
            statuses[todoCount] = false;
            dates[todoCount] = DateTime.Now;
            todoCount++;
            Console.WriteLine("Задача добавлена.");
        }

        static void ViewTodos(string arguments)
        {
            string flags = GetFlags(arguments);
            foreach (char flag in flags)
            {
                if (!"isda".Contains(flag))
                {
                    Console.WriteLine("Неизвестный флаг view.");
                    return;
                }
            }

            bool all = flags.Contains('a');
            bool showIndex = all || flags.Contains('i');
            bool showStatus = all || flags.Contains('s');
            bool showDate = all || flags.Contains('d');

            for (int i = 0; i < todoCount; i++)
            {
                string preview = todos[i].Replace('\n', ' ').Replace('\t', ' ');
                if (preview.Length > PreviewLength)
                    preview = preview[..PreviewLength] + "...";

                if (showIndex)
                    Console.Write($"{i,5} | ");
                Console.Write($"{preview,-33}");
                if (showStatus)
                {
                    string status = statuses[i] ? "выполнена" : "не выполнена";
                    Console.Write($" | {status,-12}");
                }
                if (showDate)
                    Console.Write($" | {dates[i]:dd.MM.yyyy HH:mm:ss}");
                Console.WriteLine();
            }
        }

        static bool IsExitCommand(string input)
        {
            return input == "exit";
        }

        static int GetIndex(string input)
        {
            if (!int.TryParse(input, out int index) || index < 0 || index >= todoCount)
                return InvalidIndex;

            return index;
        }

        static void MarkDone(string input)
        {
            int index = GetIndex(input);
            if (index == InvalidIndex)
            {
                Console.WriteLine("Неверный индекс.");
                return;
            }

            statuses[index] = true;
            dates[index] = DateTime.Now;
        }

        static void DeleteTodo(string input)
        {
            int index = GetIndex(input);
            if (index == InvalidIndex)
            {
                Console.WriteLine("Неверный индекс.");
                return;
            }

            for (int i = index; i < todoCount - 1; i++)
            {
                todos[i] = todos[i + 1];
                statuses[i] = statuses[i + 1];
                dates[i] = dates[i + 1];
            }

            todoCount--;
            todos[todoCount] = "";
            statuses[todoCount] = false;
            dates[todoCount] = DateTime.MinValue;
        }

        static void UpdateTodo(string input)
        {
            string[] arguments = input.Split(Separator, 2);
            int index = GetIndex(arguments[0]);
            if (index == InvalidIndex)
            {
                Console.WriteLine("Неверный индекс.");
                return;
            }

            string text = GetText(arguments.Length == 2 ? arguments[1].Trim() : "");
            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("Формат: update <idx> \"текст\"");
                return;
            }

            todos[index] = text;
            dates[index] = DateTime.Now;
        }

        static string GetText(string argument)
        {
            if (argument.Length < 2 || argument[0] != Quote || argument[^1] != Quote)
                return "";

            return argument[1..^1];
        }

        static string GetFlags(string arguments)
        {
            string flags = "";
            foreach (string part in arguments.Split(Separator, StringSplitOptions.RemoveEmptyEntries))
            {
                switch (part)
                {
                    case "--multi-line":
                    case "--multiline": flags += "m"; break;
                    case "--index": flags += "i"; break;
                    case "--status": flags += "s"; break;
                    case "--update-date": flags += "d"; break;
                    case "--all": flags += "a"; break;
                    case "read":
                        ReadTodo(arguments);
                        break;
                    default:
                        if (!part.StartsWith("-") || part.Length == 1 || part.StartsWith("--"))
                            return "?";
                        flags += part[1..];
                        break;
                }
            }
            return flags;
        }

        static string ReadMultiline()
        {
            Console.WriteLine("Для завершения введите !end на отдельной строке.");
            var text = new StringBuilder();
            while (true)
            {
                Console.Write("> ");
                string? line = Console.ReadLine();
                if (line == null)
                    return "";
                if (line == "!end")
                    break;

                text.Append(line);
                text.Append('\n');
            }

            if (text.Length > 0)
                text.Length--;

            return text.ToString();
        }

        static void ReadTodo(string input)
        {
            int index = GetIndex(input);
            if (index == InvalidIndex)
            {
                Console.WriteLine("Неверный индекс.");
                return;
            }

            Console.WriteLine(todos[index]);
            string status = statuses[index] ? "выполнена" : "не выполнена";
            Console.WriteLine($"Статус: {status}");
            Console.WriteLine($"Дата изменения: {dates[index]:dd.MM.yyyy HH:mm:ss}");
        }

        static string? ReadName(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? name = Console.ReadLine()?.Trim();
                if (name != "")
                    return name;
            }
        }
    }
}
