Console.WriteLine("TodoListApp — список задач");

Console.Write("Имя: ");
string? firstName = Console.ReadLine()?.Trim();
Console.Write("Фамилия: ");
string? lastName = Console.ReadLine()?.Trim();
Console.Write("Год рождения: ");
string? birthYearInput = Console.ReadLine();

int currentYear = DateTime.Now.Year;
if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
    !int.TryParse(birthYearInput, out int birthYear) || birthYear < 1 || birthYear > currentYear)
{
    Console.WriteLine("Введите имя, фамилию и корректный год рождения.");
    return;
}

int age = currentYear - birthYear;
Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");

string?[] todos = new string?[2];
int taskCount = 0;
Console.WriteLine("Введите help, чтобы увидеть список команд.");

while (true)
{
    Console.Write("> ");
    string? line = Console.ReadLine();
    if (line is null)
    {
        break;
    }

    string[] commandParts = line.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
    if (commandParts.Length == 0)
    {
        continue;
    }

    string command = commandParts[0];
    if (command == "exit")
    {
        Console.WriteLine("До свидания!");
        break;
    }

    switch (command)
    {
        case "help":
            Console.WriteLine("help — показать список команд");
            Console.WriteLine("profile — показать данные пользователя");
            Console.WriteLine("add \"текст задачи\" — добавить задачу");
            Console.WriteLine("view — показать все задачи");
            Console.WriteLine("exit — выйти из программы");
            break;
        case "profile":
            Console.WriteLine($"{firstName} {lastName}, {birthYear}");
            break;
        case "add":
            string arguments = commandParts.Length == 2 ? commandParts[1].Trim() : string.Empty;
            string[] quotedParts = arguments.Split('"');
            if (quotedParts.Length != 3 || quotedParts[0].Length != 0 || quotedParts[2].Length != 0 ||
                string.IsNullOrWhiteSpace(quotedParts[1]))
            {
                Console.WriteLine("Формат: add \"текст задачи\"");
                break;
            }

            if (taskCount == todos.Length)
            {
                var expandedTodos = new string?[todos.Length * 2];
                for (int index = 0; index < todos.Length; index++)
                {
                    expandedTodos[index] = todos[index];
                }

                todos = expandedTodos;
            }

            todos[taskCount] = quotedParts[1];
            taskCount++;
            Console.WriteLine("Задача добавлена.");
            break;
        case "view":
            foreach (string? task in todos)
            {
                if (!string.IsNullOrWhiteSpace(task))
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
