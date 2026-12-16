using System.Text;

namespace TodoListApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Работу выполнили Сатыров и Гапченко");

            FileManager.EnsureDataDirectory(FileManager.DataDirectory);

            Profile? profile = FileManager.LoadProfile(FileManager.ProfilePath);
            if (profile == null)
            {
                profile = ReadProfile();
                if (profile == null)
                    return;

                FileManager.SaveProfile(profile, FileManager.ProfilePath);
            }

            if (!File.Exists(FileManager.TodoPath))
                File.WriteAllText(FileManager.TodoPath, "");

            TodoList todos = FileManager.LoadTodos(FileManager.TodoPath);
            while (true)
            {
                Console.Write("> ");
                var input = Console.ReadLine()?.Trim();
                if (input == null)
                    break;

                if (input == "")
                    continue;

                ICommand command = CommandParser.Parse(input, todos, profile);
                command.Execute();
            }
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

        static Profile? ReadProfile()
        {
            string? firstName = ReadName("Введите имя: ");
            string? lastName = ReadName("Введите фамилию: ");
            if (firstName == null || lastName == null)
                return null;

            int birthYear;
            while (true)
            {
                Console.Write("Введите год рождения: ");
                string? input = Console.ReadLine();
                if (input == null)
                    return null;
                if (int.TryParse(input, out birthYear) && birthYear > 0 && birthYear <= DateTime.Now.Year)
                    break;

                Console.WriteLine("Неверный год рождения.");
            }

            var profile = new Profile(firstName, lastName, birthYear);
            int age = DateTime.Now.Year - birthYear;

            Console.WriteLine("Добавлен пользователь " + firstName + " " + lastName + ", возраст - " + age);

            return profile;
        }
    }
}
