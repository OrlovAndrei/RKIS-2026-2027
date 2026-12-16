namespace TodoListApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнили Сатыров и Гапченко");

            Console.Write("Введите имя: ");
            var firstName = Console.ReadLine();

            Console.Write("Введите фамилию: ");
            var lastName = Console.ReadLine();

            Console.Write("Введите год рождения: ");
            var yearInput = Console.ReadLine();
            var birthYear = int.Parse(yearInput ?? "");
            int age = DateTime.Now.Year - birthYear;

            Console.WriteLine("Добавлен пользователь " + firstName + " " + lastName + ", возраст - " + age);

            var todos = new string[2];
            int count = 0;

            while (true)
            {
                Console.Write("> ");
                var input = Console.ReadLine();
                if (input == null || input == "exit")
                    break;

                if (input == "")
                    continue;

                switch (input.Split(' ')[0])
                {
                    case "help":
                        Console.WriteLine("help - список команд");
                        Console.WriteLine("profile - данные пользователя");
                        Console.WriteLine("add \"текст задачи\" - добавить задачу");
                        Console.WriteLine("view - показать задачи");
                        Console.WriteLine("exit - выйти");
                        break;
                    case "profile":
                        Console.WriteLine(firstName + " " + lastName + ", " + birthYear);
                        break;
                    case "add":
                        string[] parts = input.Split('"');
                        if (parts.Length != 3 || parts[0] != "add " || parts[1] == "" || parts[2] != "")
                        {
                            Console.WriteLine("Формат: add \"текст задачи\"");
                            break;
                        }

                        if (count == todos.Length)
                        {
                            var larger = new string[todos.Length * 2];
                            for (int i = 0; i < count; i++)
                                larger[i] = todos[i];

                            todos = larger;
                        }

                        todos[count] = parts[1];
                        count++;
                        Console.WriteLine("Задача добавлена.");
                        break;
                    case "view":
                        for (int i = 0; i < count; i++)
                            Console.WriteLine(todos[i]);
                        break;
                    default:
                        Console.WriteLine("Неизвестная команда. Введите help.");
                        break;
                }
            }
        }
    }
}
