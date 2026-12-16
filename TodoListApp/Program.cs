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

        static void Main(string[] args)
        {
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
    }
}
