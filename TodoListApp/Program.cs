using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Литовченко Глеб, группа 2122");

Console.Write("Имя: ");
string firstName = Console.ReadLine()?.Trim() ?? "";
Console.Write("Фамилия: ");
string lastName = Console.ReadLine()?.Trim() ?? "";
if (firstName.Length == 0 || lastName.Length == 0)
{
    Console.WriteLine("Нужно ввести имя и фамилию.");
    return;
}

int currentYear = DateTime.Now.Year;
Console.Write("Год рождения: ");
if (!int.TryParse(Console.ReadLine(), out int birthYear) || birthYear < 1 || birthYear > currentYear)
{
    Console.WriteLine("Введите корректный год рождения.");
    return;
}

int age = currentYear - birthYear;
Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");

string?[] todos = new string?[2];
int taskCount = 0;

while (true)
{
    Console.Write("> ");
    string? input = Console.ReadLine();
    if (input is null)
    {
        break;
    }

    string[] parts = input.Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    if (parts.Length == 0)
    {
        continue;
    }

    switch (parts[0].ToLowerInvariant())
    {
        case "exit":
            return;
        case "help":
            Console.WriteLine("help — показать команды");
            Console.WriteLine("profile — показать профиль");
            Console.WriteLine("add \"текст\" — добавить задачу");
            Console.WriteLine("view — показать задачи");
            Console.WriteLine("exit — выйти");
            break;
        case "profile":
            Console.WriteLine($"{firstName} {lastName}, {birthYear}");
            break;
        case "add":
            if (parts.Length != 2 || parts[1].Length < 2 || parts[1][0] != '"' || parts[1][^1] != '"'
                || string.IsNullOrWhiteSpace(parts[1][1..^1]))
            {
                Console.WriteLine("Формат команды: add \"текст\"");
                break;
            }

            if (taskCount == todos.Length)
            {
                string?[] expanded = new string?[todos.Length * 2];
                for (int i = 0; i < todos.Length; i++)
                {
                    expanded[i] = todos[i];
                }

                todos = expanded;
            }

            todos[taskCount] = parts[1][1..^1];
            taskCount++;
            Console.WriteLine("Задача добавлена.");
            break;
        case "view":
            foreach (string? task in todos)
            {
                if (task is not null)
                {
                    Console.WriteLine(task);
                }
            }

            break;
        default:
            Console.WriteLine("Неизвестная команда. Введите help.");
            break;
    }
}
