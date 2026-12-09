Console.WriteLine("TodoListApp — учебное приложение");
Console.Write("Имя: ");
string? firstName = Console.ReadLine()?.Trim();
Console.Write("Фамилия: ");
string? lastName = Console.ReadLine()?.Trim();
Console.Write("Год рождения: ");
int currentYear = DateTime.Now.Year;
if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
    !int.TryParse(Console.ReadLine(), out int birthYear) || birthYear < 1 || birthYear > currentYear)
{
    Console.WriteLine("Проверьте имя, фамилию и год рождения.");
    return;
}

Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {currentYear - birthYear}");

string?[] todos = new string?[2];
int count = 0;
while (true)
{
    Console.Write("> ");
    string? input = Console.ReadLine();
    if (input is null)
        break;

    string[] parts = input.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
    string command = parts.Length == 0 ? "" : parts[0].ToLowerInvariant();
    string argument = parts.Length < 2 ? "" : parts[1].Trim();
    switch (command)
    {
        case "help":
            Console.WriteLine("help — команды, profile — профиль, add \"текст\" — добавить, view — список, exit — выход");
            break;
        case "profile":
            Console.WriteLine($"{firstName} {lastName}, {birthYear}");
            break;
        case "add":
            if (argument.Length < 3 || argument[0] != '"' || argument[^1] != '"' ||
                string.IsNullOrWhiteSpace(argument[1..^1]))
            {
                Console.WriteLine("Формат: add \"текст задачи\"");
                break;
            }

            if (count == todos.Length)
            {
                string?[] expanded = new string?[todos.Length * 2];
                for (int i = 0; i < todos.Length; i++)
                    expanded[i] = todos[i];
                todos = expanded;
            }
            todos[count++] = argument[1..^1];
            break;
        case "view":
            foreach (string? task in todos)
                if (!string.IsNullOrEmpty(task))
                    Console.WriteLine(task);
            break;
        case "exit":
            return;
        case "":
            break;
        default:
            Console.WriteLine("Неизвестная команда. Введите help.");
            break;
    }
}
