Console.WriteLine("TodoListApp — консольный список задач");

Console.Write("Введите имя: ");
string? firstName = Console.ReadLine();

Console.Write("Введите фамилию: ");
string? lastName = Console.ReadLine();

Console.Write("Введите год рождения: ");
string? birthYearInput = Console.ReadLine();

if (string.IsNullOrWhiteSpace(firstName) ||
    string.IsNullOrWhiteSpace(lastName) ||
    !int.TryParse(birthYearInput, out int birthYear))
{
    Console.WriteLine("Некорректные данные пользователя.");
    return;
}

int age = DateTime.Now.Year - birthYear;
Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст — {age}.");

string?[] todos = new string?[2];
int todoCount = 0;

while (true)
{
    Console.Write("> ");
    string? input = Console.ReadLine();
    if (input is null)
        break;

    string[] commandParts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
    if (commandParts.Length == 0)
        continue;

    switch (commandParts[0].ToLowerInvariant())
    {
        case "help":
            ShowHelp();
            break;
        case "profile":
            Console.WriteLine($"{firstName} {lastName}, {birthYear}");
            break;
        case "add":
            string[] quotedParts = input.Split('"');
            if (quotedParts.Length < 3 || string.IsNullOrWhiteSpace(quotedParts[1]))
            {
                Console.WriteLine("Формат команды: add \"текст задачи\"");
                break;
            }

            AddTodo(quotedParts[1]);
            break;
        case "view":
            ViewTodos();
            break;
        case "exit":
            return;
        default:
            Console.WriteLine("Неизвестная команда. Введите help.");
            break;
    }
}

void AddTodo(string text)
{
    if (todoCount == todos.Length)
    {
        string?[] largerTodos = new string?[todos.Length * 2];
        for (int i = 0; i < todos.Length; i++)
            largerTodos[i] = todos[i];

        todos = largerTodos;
    }

    todos[todoCount] = text;
    todoCount++;
    Console.WriteLine("Задача добавлена.");
}

void ViewTodos()
{
    if (todoCount == 0)
    {
        Console.WriteLine("Список задач пуст.");
        return;
    }

    for (int i = 0; i < todoCount; i++)
        Console.WriteLine(todos[i]);
}

void ShowHelp()
{
    Console.WriteLine("help    — список команд");
    Console.WriteLine("profile — показать профиль");
    Console.WriteLine("add     — добавить задачу: add \"текст задачи\"");
    Console.WriteLine("view    — показать задачи");
    Console.WriteLine("exit    — завершить работу");
}
