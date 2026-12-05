const int InitialCapacity = 2;
const int GrowthFactor = 2;
const int MaxPreviewLength = 30;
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
    else if (input.Equals("view", StringComparison.OrdinalIgnoreCase) ||
             input.StartsWith("view ", StringComparison.OrdinalIgnoreCase))
    {
        ViewTasks(input);
    }
    else if (input.StartsWith("read", StringComparison.OrdinalIgnoreCase))
    {
        ReadTask(input);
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
    Console.WriteLine("add \"task\" - Add a single-line task");
    Console.WriteLine("add --multiline (-m) - Add a multi-line task (finish with '!end')");
    Console.WriteLine("view [flags] - View tasks in a table. Flags: -i (--index), -s (--status), -d (--update-date), -a (--all)");
    Console.WriteLine("read <idx> - Show full details of a specific task");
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


void ViewTasks(string commandInput)
{
    if (taskCount == 0)
    {
        Console.WriteLine("No tasks found.");
        return;
    }

    bool showIndex = false;
    bool showStatus = false;
    bool showDate = false;

    string[] tokens = commandInput.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    for (int i = 1; i < tokens.Length; i++)
    {
        string flag = tokens[i].ToLower();
        if (flag == "--all" || flag == "-a")
        {
            showIndex = showStatus = showDate = true;
        }
        else if (flag == "--index")
        {
            showIndex = true;
        }
        else if (flag == "--status")
        {
            showStatus = true;
        }
        else if (flag == "--update-date")
        {
            showDate = true;
        }
        else if (flag.StartsWith("-") && !flag.StartsWith("--") && flag.Length > 1)
        {
            foreach (char c in flag.Substring(1))
            {
                if (c == 'a') showIndex = showStatus = showDate = true;
                else if (c == 'i') showIndex = true;
                else if (c == 's') showStatus = true;
                else if (c == 'd') showDate = true;
                else
                {
                    Console.WriteLine($"Error: Unknown flag '-{c}'.");
                    return;
                }
            }
        }
        else
        {
            Console.WriteLine($"Error: Unknown flag '{tokens[i]}'.");
            return;
        }
    }


    string header = "";
    if (showIndex) header += "ID".PadRight(6) + " | ";
    header += "Task".PadRight(MaxPreviewLength + 2);
    if (showStatus) header += " | " + "Status".PadRight(14);
    if (showDate) header += " | " + "Updated".PadRight(18);

    Console.WriteLine(header);
    Console.WriteLine(new string('-', header.Length));


    for (int i = 0; i < taskCount; i++)
    {
        string singleLineText = (todos[i] ?? "").Replace("\n", " ").Replace("\r", "");
        string previewText = singleLineText.Length > MaxPreviewLength
            ? singleLineText.Substring(0, MaxPreviewLength - 3) + "..."
            : singleLineText;

        string row = "";
        if (showIndex) row += (i + 1).ToString().PadRight(6) + " | ";
        row += previewText.PadRight(MaxPreviewLength + 2);
        if (showStatus)
        {
            string statusText = statuses[i] ? "выполнена" : "не выполнена";
            row += " | " + statusText.PadRight(14);
        }
        if (showDate)
        {
            row += " | " + dates[i].ToString("dd.MM.yyyy HH:mm").PadRight(18);
        }

        Console.WriteLine(row);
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

void ReadTask(string commandInput)
{
    string[] parts = commandInput.Split(new[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);

    if (parts.Length < 2 || !int.TryParse(parts[1], out int taskNumber))
    {
        Console.WriteLine("Error: Invalid index. Use: read <idx>");
        return;
    }

    int index = taskNumber - 1;
    if (index < 0 || index >= taskCount)
    {
        Console.WriteLine("Error: Task with this index does not exist.");
        return;
    }

    string statusText = statuses[index] ? "выполнена" : "не выполнена";
    Console.WriteLine(SubSeparatorLine);
    Console.WriteLine($"Task #{taskNumber}");
    Console.WriteLine($"Status: {statusText}");
    Console.WriteLine($"Last updated: {dates[index]:dd.MM.yyyy HH:mm}");
    Console.WriteLine("Text:");
    Console.WriteLine(todos[index]);
    Console.WriteLine(SubSeparatorLine);
}

