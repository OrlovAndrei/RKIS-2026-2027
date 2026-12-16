using System.Text;

namespace TodoListApp
{
    internal class Program
    {
        const char Separator = ' ';
        const char Quote = '"';

        private static readonly TodoList todos = new TodoList();
        const int InvalidIndex = -1;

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

            var profile = new Profile(firstName, lastName, birthYear);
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
                        ShowProfile(profile);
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

        static void ShowProfile(Profile profile)
        {
            Console.WriteLine(profile.GetInfo());
        }

        static void AddTodo(string input)
        {
            string text = GetFlags(input) == "m" ? ReadMultiline() : GetText(input);
            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("Формат: add \"текст задачи\"");
                return;
            }

            todos.Add(new TodoItem(text));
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

            todos.View(showIndex, showStatus, showDate);
        }

        static bool IsExitCommand(string input)
        {
            return input == "exit";
        }

        static int GetIndex(string input)
        {
            if (!int.TryParse(input, out int index) || todos.GetItem(index) == null)
                return InvalidIndex;

            return index;
        }

        static void MarkDone(string input)
        {
            TodoItem? item = FindTodo(input);
            if (item == null)
            {
                Console.WriteLine("Неверный индекс.");
                return;
            }

            item.MarkDone();
        }

        static void DeleteTodo(string input)
        {
            int index = GetIndex(input);
            if (index == InvalidIndex)
            {
                Console.WriteLine("Неверный индекс.");
                return;
            }

            todos.Delete(index);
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

            todos.GetItem(index)?.UpdateText(text);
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

            Console.WriteLine(todos.GetItem(index)?.GetFullInfo());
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

        static TodoItem? FindTodo(string input)
        {
            if (!int.TryParse(input, out int index))
                return null;

            return todos.GetItem(index);
        }
    }
}
