namespace TodoListApp;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("Работу выполнили Гущин и Антонян");
        Console.WriteLine("Добро пожаловать в TodoListApp!");
        if (ReadProfile() is not { } profile)
            return;

        var todoList = new TodoList();
        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();
            if (input is null)
                return;

            ICommand command = CommandParser.Parse(input, todoList, profile);
            command.Execute();
            if (command is ExitCommand)
                return;
        }
    }

    private static Profile? ReadProfile()
    {
        Console.Write("Имя: ");
        string? firstName = Console.ReadLine();
        Console.Write("Фамилия: ");
        string? lastName = Console.ReadLine();
        Console.Write("Год рождения: ");
        string? yearInput = Console.ReadLine();

        int currentYear = DateTime.Now.Year;
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
            !int.TryParse(yearInput, out int birthYear) || birthYear < 1 || birthYear > currentYear)
        {
            Console.WriteLine("Проверьте имя, фамилию и год рождения.");
            return null;
        }

        int age = currentYear - birthYear;
        firstName = firstName.Trim();
        lastName = lastName.Trim();
        Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");
        return new Profile(firstName, lastName, birthYear);
    }
}
