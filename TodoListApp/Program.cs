namespace TodoListApp;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("Работу выполнили Гущин и Антонян");
        Console.WriteLine("Добро пожаловать в TodoListApp!");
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
            return;
        }

        firstName = firstName.Trim();
        lastName = lastName.Trim();
        int age = currentYear - birthYear;
        Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");

        string?[] todos = new string?[2];
        int count = 0;
        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();
            if (input is null)
                return;

            string[] parts = input.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (parts.Length == 0)
                continue;

            switch (parts[0].ToLowerInvariant())
            {
                case "help":
                    Console.WriteLine("help — список команд");
                    Console.WriteLine("profile — имя, фамилия и год рождения");
                    Console.WriteLine("add \"текст\" — добавить задачу");
                    Console.WriteLine("view — показать задачи");
                    Console.WriteLine("exit — выйти");
                    break;
                case "profile":
                    Console.WriteLine($"{firstName} {lastName}, {birthYear}");
                    break;
                case "add":
                    if (parts.Length != 2 || parts[1].Length < 2 || parts[1][0] != '"' || parts[1][^1] != '"' ||
                        string.IsNullOrWhiteSpace(parts[1][1..^1]))
                    {
                        Console.WriteLine("Формат: add \"текст задачи\"");
                        break;
                    }

                    if (count == todos.Length)
                    {
                        var expanded = new string?[todos.Length * 2];
                        for (int index = 0; index < count; index++)
                            expanded[index] = todos[index];
                        todos = expanded;
                    }

                    todos[count++] = parts[1][1..^1];
                    Console.WriteLine("Задача добавлена.");
                    break;
                case "view":
                    foreach (string? task in todos)
                    {
                        if (!string.IsNullOrEmpty(task))
                            Console.WriteLine(task);
                    }
                    break;
                case "exit":
                    return;
                default:
                    Console.WriteLine("Неизвестная команда. Введите help.");
                    break;
            }
        }
    }
}
