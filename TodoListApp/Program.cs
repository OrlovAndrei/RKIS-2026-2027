const int InitialCapacity = 2;
const int GrowthFactor = 2;
const string AuthorName = "Nozdrin VV";
const string SeparatorLine = "=============================================";
const string SubSeparatorLine = "---------------------------------------------";

Console.WriteLine($"Application developed by: {AuthorName}");
Console.WriteLine(SeparatorLine);

Console.Write("Enter your name: ");
string firstName = Console.ReadLine() ?? "";

Console.Write("Enter your surname: ");
string lastName = Console.ReadLine() ?? "";

Console.Write("Enter your birth year: ");
string? birthYearInput = Console.ReadLine();

if (!int.TryParse(birthYearInput, out int birthYear))
{
    birthYear = DateTime.Now.Year;
    Console.WriteLine("Invalid year format. Defaulting to current year.");
}

int currentYear = DateTime.Now.Year;
int userAge = currentYear - birthYear;

Console.WriteLine(SubSeparatorLine);
Console.WriteLine($"User added: {firstName} {lastName}, age - {userAge}");
Console.WriteLine("Welcome to TodoListApp! Type 'help' to see available commands.");
Console.WriteLine(SubSeparatorLine);

string[] todos = new string[InitialCapacity];
bool[] statuses = new bool[InitialCapacity];
DateTime[] dates = new DateTime[InitialCapacity];
int taskCount = 0;


while (true)
{
    Console.Write("Enter command: ");
    string input = Console.ReadLine()?.Trim() ?? "";

    if (string.IsNullOrWhiteSpace(input)) continue;


    if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Goodbye!");
        break;
    }
    else if (input.Equals("help", StringComparison.OrdinalIgnoreCase))
    {
        ShowHelp();
    }
    else if (input.Equals("profile", StringComparison.OrdinalIgnoreCase))
    {
        ShowProfile(firstName, lastName, birthYear, userAge);
    }
    else if (input.StartsWith("add", StringComparison.OrdinalIgnoreCase))
    {
        AddTask(input);
    }
    else if (input.Equals("view", StringComparison.OrdinalIgnoreCase))
    {
        ViewTasks();
    }
    else if (input.StartsWith("done", StringComparison.OrdinalIgnoreCase))
    {
        CompleteTask(input);
    }
    else if (input.StartsWith("delete", StringComparison.OrdinalIgnoreCase))
    {
        DeleteTask(input);
    }
    else if (input.StartsWith("update", StringComparison.OrdinalIgnoreCase))
    {
        UpdateTask(input);
    }

    else
    {
        Console.WriteLine("Command not found. Type 'help' to see available commands.");
    }
}

void ShowHelp()
{
    Console.WriteLine("Available commands:");
    Console.WriteLine("help - Show all available commands with description");
    Console.WriteLine("profile - Display user profile details");
    Console.WriteLine("add \"task\" - Add a new task");
    Console.WriteLine("view - View all tasks");
    Console.WriteLine("done <idx> - Mark a task as completed");
    Console.WriteLine("delete <idx> - Delete a task by index");
    Console.WriteLine("update <idx> \"new_text\" - Update task text");
    Console.WriteLine("exit - Exit the application");
}

void ShowProfile(string name, string surname, int year, int age)
{
    Console.WriteLine($"User Profile: {name} {surname}, Born: {year} (Age: {age})");
}

void AddTask(string commandInput)
{
    string[] parts = commandInput.Split(new[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);

    if (parts.Length < 2 || string.IsNullOrWhiteSpace(parts[1]))
    {
        Console.WriteLine("Error: Task description cannot be empty. Use: add \"task\" or add --multiline (-m)");
        return;
    }

    string argument = parts[1].Trim();

    if (argument.Equals("--multiline", StringComparison.OrdinalIgnoreCase) ||
        argument.Equals("-m", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Enter task lines (type '!end' on a new line to finish):");
        List<string> lines = new List<string>();

        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line == null) continue;

            if (line.Trim().Equals("!end", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }
            lines.Add(line);
        }

        if (lines.Count == 0)
        {
            Console.WriteLine("Error: Multiline task cannot be empty.");
            return;
        }

        string fullText = string.Join("\n", lines);
        SaveNewTask(fullText);
        Console.WriteLine("Multiline task added.");
    }
    else
    {
        string taskText = argument.Trim('"');
        if (string.IsNullOrWhiteSpace(taskText))
        {
            Console.WriteLine("Error: Task description cannot be empty.");
            return;
        }

        SaveNewTask(taskText);
        Console.WriteLine($"Task added: {taskText}");
    }
}

void SaveNewTask(string text)
{
    if (taskCount >= todos.Length)
    {
        ExpandArrays();
    }

    todos[taskCount] = text;
    statuses[taskCount] = false;
    dates[taskCount] = DateTime.Now;
    taskCount++;
}


void ViewTasks()
{
    Console.WriteLine("Tasks:");
    if (taskCount == 0)
    {
        Console.WriteLine("No tasks found");
        return;
    }

    for (int i = 0; i < taskCount; i++)
    {
        string statusText = statuses[i] ? "сделано" : "не сделано";
        string formattedDate = dates[i].ToString("dd.MM.yyyy HH:mm");
        Console.WriteLine($"{i + 1} {todos[i]} {statusText} {formattedDate}");
    }
}

void ExpandArrays()
{
    int newSize = todos.Length * GrowthFactor;
    Console.WriteLine($"[System] Arrays full ({todos.Length} items). Resizing to {newSize}...");

    string[] newTodos = new string[newSize];
    bool[] newStatuses = new bool[newSize];
    DateTime[] newDates = new DateTime[newSize];

    for (int i = 0; i < taskCount; i++)
    {
        newTodos[i] = todos[i];
        newStatuses[i] = statuses[i];
        newDates[i] = dates[i];
    }

    todos = newTodos;
    statuses = newStatuses;
    dates = newDates;
}

void CompleteTask(string commandInput)
{
    string[] parts = commandInput.Split(new[] { ' ' }, 2);

    if (parts.Length < 2 || !int.TryParse(parts[1], out int taskNumber))
    {
        Console.WriteLine("Error: Invalid index. Use: done <idx>");
        return;
    }

    int index = taskNumber - 1;
    if (index < 0 || index >= taskCount)
    {
        Console.WriteLine("Error: Task with this index does not exist.");
        return;
    }

    statuses[index] = true;
    dates[index] = DateTime.Now;
    Console.WriteLine($"Task #{taskNumber} marked as done.");
}

void DeleteTask(string commandInput)
{
    string[] parts = commandInput.Split(new[] { ' ' }, 2);

    if (parts.Length < 2 || !int.TryParse(parts[1], out int taskNumber))
    {
        Console.WriteLine("Error: Invalid index. Use: delete <idx>");
        return;
    }

    int index = taskNumber - 1;
    if (index < 0 || index >= taskCount)
    {
        Console.WriteLine("Error: Task with this index does not exist.");
        return;
    }

    for (int i = index; i < taskCount - 1; i++)
    {
        todos[i] = todos[i + 1];
        statuses[i] = statuses[i + 1];
        dates[i] = dates[i + 1];
    }

    taskCount--;
    todos[taskCount] = null!;
    statuses[taskCount] = false;
    dates[taskCount] = default;

    Console.WriteLine($"Task #{taskNumber} deleted.");
}
void UpdateTask(string commandInput)
{
    string[] parts = commandInput.Split(new[] { ' ' }, 3);

    if (parts.Length < 3 || !int.TryParse(parts[1], out int taskNumber) || string.IsNullOrWhiteSpace(parts[2]))
    {
        Console.WriteLine("Error: Invalid format. Use: update <idx> \"new_text\"");
        return;
    }

    int index = taskNumber - 1;
    if (index < 0 || index >= taskCount)
    {
        Console.WriteLine("Error: Task with this index does not exist.");
        return;
    }

    string newText = parts[2].Trim('"');
    if (string.IsNullOrWhiteSpace(newText))
    {
        Console.WriteLine("Error: New task text cannot be empty.");
        return;
    }

    todos[index] = newText;
    dates[index] = DateTime.Now;
    Console.WriteLine($"Task #{taskNumber} updated.");
}
