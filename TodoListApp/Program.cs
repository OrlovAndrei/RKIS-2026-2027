// Вогуль Григорий, группа 3831.9
Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Вогуль Григорий, группа 3831.9");
try
{
    var profile = new Profile(ConsoleInput.Required("Имя: "), ConsoleInput.Required("Фамилия: "), ConsoleInput.BirthYear());
    Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}");
    var todos = new TodoList();
    while (true)
    {
        Console.Write("Команда: ");
        string? input = Console.ReadLine();
        if (input == null) break;
        try
        {
            string[] parts = input.Trim().Split(' ', 2, StringSplitOptions.TrimEntries);
            string arguments = parts.Length == 2 ? parts[1] : "";
            switch (parts[0].ToLowerInvariant())
            {
                case "help": ShowHelp(); break;
                case "profile": Console.WriteLine(profile.GetInfo()); break;
                case "add": todos.Add(new TodoItem(Text(arguments))); break;
                case "view":
                    var flags = ViewOptions.Parse(arguments);
                    todos.View(flags.Index, flags.Status, flags.Date);
                    break;
                case "read": Console.WriteLine(todos.GetItem(Index(arguments)).GetFullInfo()); break;
                case "done": todos.GetItem(Index(arguments)).MarkDone(); break;
                case "delete": todos.Delete(Index(arguments)); break;
                case "update":
                    string[] fields = arguments.Split(' ', 2, StringSplitOptions.TrimEntries);
                    if (fields.Length != 2) throw new ArgumentException("Укажите индекс и текст.");
                    todos.GetItem(Index(fields[0])).UpdateText(Text(fields[1]));
                    break;
                case "exit": return;
                default: Console.WriteLine("Неизвестная команда. Введите help."); break;
            }
        }
        catch (ArgumentException error) { Console.WriteLine(error.Message); }
    }
}
catch (EndOfStreamException) { }

static int Index(string value)
{
    if (!int.TryParse(value, out int index) || index < 0)
        throw new ArgumentException("Укажите индекс задачи от нуля.");
    return index;
}

static string Text(string value)
{
    string text = ConsoleInput.TaskText(value);
    if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Введите текст задачи.");
    return text;
}

static void ShowHelp()
{
    Console.WriteLine("""
        help — справка, profile — профиль, exit — выход
        add <текст> — добавить задачу, add -m или --multiline — ввод до !end
        view — таблица, --index (-i), --status (-s), --update-date (-d), --all (-a)
        read <индекс> — подробности, done <индекс> — выполнить
        update <индекс> <текст> — изменить, delete <индекс> — удалить
        """);
}
