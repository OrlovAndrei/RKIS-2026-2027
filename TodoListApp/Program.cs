using System.Text;

namespace TodoListApp
{
    internal class Program
    {
        const int StartSize = 2;
        const int SizeMultiplier = 2;
        const int QuotedPartCount = 3;
        const char Separator = ' ';
        const char Quote = '"';

        static string[] todos = new string[StartSize];
        static bool[] statuses = new bool[StartSize];
        static DateTime[] dates = new DateTime[StartSize];
        static int todoCount;

        const int InvalidIndex = -1;

        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Работу выполнили Сатыров и Гапченко");

            Console.Write("Введите имя: ");
            string firstName = Console.ReadLine() ?? "";

            Console.Write("Введите фамилию: ");
            string lastName = Console.ReadLine() ?? "";

            Console.Write("Введите год рождения: ");
            var yearInput = Console.ReadLine();
            var birthYear = int.Parse(yearInput ?? "");
            int age = DateTime.Now.Year - birthYear;

            Console.WriteLine("Добавлен пользователь " + firstName + " " + lastName + ", возраст - " + age);

            while (true)
            {
                Console.Write("> ");
                var input = Console.ReadLine();
                if (input == null || IsExitCommand(input))
                    break;

                if (input == "")
                    continue;

                switch (input.Split(Separator)[0])
                {
                    case "help":
                        ShowHelp();
                        break;
                    case "profile":
                        ShowProfile(firstName, lastName, birthYear);
                        break;
                    case "add":
                        AddTodo(input);
                        break;
                    case "view":
                        ViewTodos();
                        break;
                    case "done":
                        MarkDone(input);
                        break;
                    case "delete":
                        DeleteTodo(input);
                        break;
                    case "update":
                        UpdateTodo(input);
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
            Console.WriteLine("view - показать задачи");
            Console.WriteLine("done <idx> - отметить выполнение");
            Console.WriteLine("delete <idx> - удалить задачу");
            Console.WriteLine("update <idx> \"текст\" - изменить задачу");
            Console.WriteLine("exit - выйти");
        }

        static void ShowProfile(string firstName, string lastName, int birthYear)
        {
            Console.WriteLine(firstName + " " + lastName + ", " + birthYear);
        }

        static void AddTodo(string input)
        {
            string[] parts = input.Split(Quote);
            if (parts.Length != QuotedPartCount || parts[0] != "add " || parts[1] == "" || parts[2] != "")
            {
                Console.WriteLine("Формат: add \"текст задачи\"");
                return;
            }

            if (todoCount == todos.Length)
                ExpandArrays();

            todos[todoCount] = parts[1];
            statuses[todoCount] = false;
            dates[todoCount] = DateTime.Now;
            todoCount++;
            Console.WriteLine("Задача добавлена.");
        }

        static void ViewTodos()
        {
            for (int i = 0; i < todoCount; i++)
            {
                string status = statuses[i] ? "сделано" : "не сделано";
                Console.WriteLine(i + " " + todos[i] + " " + status + " " + dates[i]);
            }
        }

        static bool IsExitCommand(string input)
        {
            return input == "exit";
        }

        static int GetIndex(string input)
        {
            string[] parts = input.Split(Separator);
            if (parts.Length < 2 || parts[1] == "")
                return InvalidIndex;

            int index = 0;
            foreach (char digit in parts[1])
            {
                if (digit < '0' || digit > '9' || index > (int.MaxValue - (digit - '0')) / 10)
                    return InvalidIndex;

                index = index * 10 + (digit - '0');
            }

            return index < todoCount ? index : InvalidIndex;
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
            int index = GetIndex(input);
            if (index == InvalidIndex)
            {
                Console.WriteLine("Неверный индекс.");
                return;
            }

            string[] parts = input.Split(Quote);
            if (parts.Length != QuotedPartCount || parts[1] == "" || parts[2] != "")
            {
                Console.WriteLine("Формат: update <idx> \"текст\"");
                return;
            }

            todos[index] = parts[1];
            dates[index] = DateTime.Now;
        }
    }
}
