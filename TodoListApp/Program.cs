using System;
using System.Collections.Generic;

// Класс задачи: хранит данные и умеет сам их менять и описывать
class TodoItem
{
    // Максимальная длина текста задачи в кратком выводе
    public const int MaxShortTextLength = 30;

    public string Text { get; private set; }
    public bool IsDone { get; private set; }
    public DateTime LastUpdate { get; private set; }

    public TodoItem(string text)
    {
        Text = text;
        IsDone = false;
        LastUpdate = DateTime.Now;
    }

    // Отмечает задачу выполненной и обновляет дату
    public void MarkDone()
    {
        IsDone = true;
        LastUpdate = DateTime.Now;
    }

    // Изменяет текст и обновляет дату
    public void UpdateText(string newText)
    {
        Text = newText;
        LastUpdate = DateTime.Now;
    }

    // Только текст в одну строку, обрезанный до 30 символов
    public string GetShortText()
    {
        if (string.IsNullOrEmpty(Text))
            return "";

        string singleLine = Text.Replace("\r\n", " ").Replace("\n", " ");

        if (singleLine.Length > MaxShortTextLength)
            return singleLine.Substring(0, MaxShortTextLength - 3) + "...";

        return singleLine;
    }

    public string GetStatusText()
    {
        return IsDone ? "Выполнено" : "Не выполнено";
    }

    public string GetDateText()
    {
        return LastUpdate.ToString("dd.MM.yyyy HH:mm:ss");
    }

    // Краткая информация: текст (до 30 символов), статус, дата
    public string GetShortInfo()
    {
        return $"{GetShortText()} | {GetStatusText()} | {GetDateText()}";
    }

    // Полное описание: полный текст, статус, дата
    public string GetFullInfo()
    {
        return $"{Text}\nСтатус: {GetStatusText()}\nДата последнего изменения: {GetDateText()}";
    }
}

// Список задач на основе обычного массива, который сам увеличивается при переполнении
class TodoList
{
    private TodoItem[] items = new TodoItem[2];
    private int count = 0;

    // Сколько задач сейчас в списке (а не размер массива)
    public int Count
    {
        get { return count; }
    }

    // Добавляет задачу; если массив заполнен — увеличивает его
    public void Add(TodoItem item)
    {
        if (count == items.Length)
        {
            items = IncreaseArray(items, item);
        }
        else
        {
            items[count] = item;
        }

        count++;
    }

    // Удаляет задачу по индексу (с 0), сдвигая остальные влево
    public void Delete(int index)
    {
        if (index < 0 || index >= count)
            throw new ArgumentOutOfRangeException(nameof(index));

        for (int i = index; i < count - 1; i++)
            items[i] = items[i + 1];

        items[count - 1] = null!;
        count--;
    }

    // Возвращает задачу по индексу (с 0)
    public TodoItem GetItem(int index)
    {
        if (index < 0 || index >= count)
            throw new ArgumentOutOfRangeException(nameof(index));

        return items[index];
    }

    // Выводит задачи таблицей; колонки зависят от флагов (колонка "Задача" есть всегда)
    public void View(bool showIndex, bool showDone, bool showDate)
    {
        if (count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        const int indexWidth = 4;
        const int textWidth = TodoItem.MaxShortTextLength;
        const int statusWidth = 12; // длина "Не выполнено"
        const int dateWidth = 19;   // длина "dd.MM.yyyy HH:mm:ss"

        // Заголовок
        List<string> header = new List<string>();
        if (showIndex) header.Add("№".PadRight(indexWidth));
        header.Add("Задача".PadRight(textWidth));
        if (showDone) header.Add("Статус".PadRight(statusWidth));
        if (showDate) header.Add("Дата".PadRight(dateWidth));

        string headerLine = string.Join(" | ", header);
        Console.WriteLine(headerLine);
        Console.WriteLine(new string('-', headerLine.Length));

        // Строки
        for (int i = 0; i < count; i++)
        {
            TodoItem item = items[i];
            List<string> row = new List<string>();

            if (showIndex) row.Add((i + 1).ToString().PadRight(indexWidth));
            row.Add(item.GetShortText().PadRight(textWidth));
            if (showDone) row.Add(item.GetStatusText().PadRight(statusWidth));
            if (showDate) row.Add(item.GetDateText().PadRight(dateWidth));

            Console.WriteLine(string.Join(" | ", row));
        }
    }

    // Создаёт массив вдвое больше, копирует в него задачи и кладёт новую задачу следом.
    // Возвращает новый массив. Используется только внутри класса.
    private TodoItem[] IncreaseArray(TodoItem[] items, TodoItem item)
    {
        TodoItem[] bigger = new TodoItem[items.Length * 2];

        for (int i = 0; i < items.Length; i++)
            bigger[i] = items[i];

        bigger[items.Length] = item;
        return bigger;
    }
}

// Данные пользователя
class Profile
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int BirthYear { get; set; }

    public Profile(string firstName, string lastName, int birthYear)
    {
        FirstName = firstName;
        LastName = lastName;
        BirthYear = birthYear;
    }

    // "Имя Фамилия, возраст N"
    public string GetInfo()
    {
        int age = DateTime.Now.Year - BirthYear;
        return $"{FirstName} {LastName}, возраст {age}";
    }
}

class Program
{
    static int year = DateTime.Now.Year;

    static Profile profile = new Profile("", "", 0);
    static TodoList todoList = new TodoList();

    static void Main()
    {
        Console.WriteLine("Работу выполнили Береснев Роман и Кузнецов Александр");

        RegisterUser();
        RunCommandLoop();
    }

    static void RegisterUser()
    {
        Console.Write("Введите свое имя: ");
        string firstName = Console.ReadLine() ?? "";

        Console.Write("Введите свою фамилию: ");
        string lastName = Console.ReadLine() ?? "";

        int birthYear = ReadYearOfBirth();

        profile = new Profile(firstName, lastName, birthYear);
        Console.WriteLine($"Добавлен пользователь: {profile.GetInfo()}");
    }

    static int ReadYearOfBirth()
    {
        int result;
        while (true)
        {
            Console.Write("Введите свой год рождения: ");
            string input = Console.ReadLine() ?? "";
            if (int.TryParse(input, out result) && result > 1900 && result <= year)
                return result;
            Console.WriteLine($"Ошибка: введите корректный год рождения (от 1900 до {year}).");
        }
    }

    static void RunCommandLoop()
    {
        bool running = true;

        while (running)
        {
            Console.Write("Введите команду: ");
            // ReadLine может вернуть null (например, конец ввода) — подставляем пустую строку
            string userInput = (Console.ReadLine() ?? "").Trim();

            switch (userInput)
            {
                case "exit":
                    Console.WriteLine("Завершение работы программы");
                    running = false;
                    break;

                case "help":
                    PrintHelp();
                    break;

                case "profile":
                    Console.WriteLine(profile.GetInfo());
                    break;

                case "view":
                    ViewTasks(""); // без флагов
                    break;

                case string s when s.StartsWith("view "):
                    ViewTasks(s.Substring(5).Trim());
                    break;

                case string s when s.StartsWith("add "):
                    AddTask(s.Substring(4).Trim());
                    break;

                case string s when s.StartsWith("done "):
                    DoneTask(s.Substring(5).Trim());
                    break;

                case string s when s.StartsWith("delete "):
                    DeleteTask(s.Substring(7).Trim());
                    break;

                case string s when s.StartsWith("update "):
                    UpdateTask(s.Substring(7).Trim());
                    break;

                case string s when s.StartsWith("read "):
                    ReadTask(s.Substring(5).Trim());
                    break;

                default:
                    Console.WriteLine("Неизвестная команда, введите help для вывода списка команд");
                    break;
            }
        }
    }

    static void PrintHelp()
    {
        Console.WriteLine("help — выводит это сообщение.");
        Console.WriteLine("profile — выводит данные пользователя в формате: <Имя> <Фамилия>, возраст <N>.");
        Console.WriteLine("add \"текст задачи\" — добавляет новую задачу (текст обязательно в кавычках).");
        Console.WriteLine("add --multiline (-m) — многострочный режим: вводите строки, завершение — !end. Все строки сохраняются как одна задача.");
        Console.WriteLine("view — выводит таблицу только с текстами задач (обрезаются до 30 символов).");
        Console.WriteLine("view [флаги] — флаги можно комбинировать (view -i -s, view -is, view --all):");
        Console.WriteLine("    --index, -i        показывать индекс задачи");
        Console.WriteLine("    --status, -s       показывать статус задачи");
        Console.WriteLine("    --update-date, -d  показывать дату последнего изменения");
        Console.WriteLine("    --all, -a          показывать все данные сразу");
        Console.WriteLine("done <index> — отмечает задачу как выполненную.");
        Console.WriteLine("update <index> <текст обновления> — изменяет созданную задачу.");
        Console.WriteLine("delete <index> — удаление задачи.");
        Console.WriteLine("read <index> — выводит полный текст задачи, статус и дату последнего изменения.");
        Console.WriteLine("exit - завершает цикл и останавливает выполнение программы.");
    }

    // ---------- add ----------

    static void AddTask(string raw)
    {
        // Смотрим на первое слово: если это флаг многострочного режима — переходим в него
        string[] parts = raw.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length > 0 && IsMultilineFlag(parts[0]))
        {
            if (parts.Length > 1)
            {
                Console.WriteLine("Ошибка: с флагом --multiline (-m) текст в команде не указывается. Просто введите: add -m");
                return;
            }

            AddMultilineTask();
            return;
        }

        // Обычный режим: текст задачи обязан быть в кавычках
        if (raw.Length >= 2 && raw.StartsWith("\"") && raw.EndsWith("\""))
        {
            string task = raw.Substring(1, raw.Length - 2);
            SaveTask(task);
        }
        else
        {
            Console.WriteLine("Ошибка: текст задачи должен быть в кавычках. Пример: add \"купить хлеб\". Либо используйте флаг --multiline (-m).");
        }
    }

    static bool IsMultilineFlag(string token)
    {
        return token == "--multiline" || token == "-m";
    }

    // Многострочный режим: читаем строки до "!end" и сохраняем одной задачей
    static void AddMultilineTask()
    {
        Console.WriteLine("Многострочный режим. Вводите строки, для завершения введите !end");

        List<string> lines = new List<string>();
        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();

            // null — поток ввода закончился, завершаем ввод так же, как по !end
            if (line == null || line.Trim() == "!end")
                break;

            lines.Add(line);
        }

        if (lines.Count == 0)
        {
            Console.WriteLine("Ошибка: задача пуста, ничего не добавлено.");
            return;
        }

        SaveTask(string.Join("\n", lines));
    }

    // Общая логика добавления: создаём TodoItem и кладём его в TodoList
    static void SaveTask(string task)
    {
        TodoItem item = new TodoItem(task);
        todoList.Add(item);
        Console.WriteLine($"Добавлено: {item.GetShortText()}");
    }

    // ---------- view ----------

    static void ViewTasks(string flagsArg)
    {
        if (!TryParseViewFlags(flagsArg, out bool showIndex, out bool showStatus, out bool showDate))
            return;

        todoList.View(showIndex, showStatus, showDate);
    }

    // Разбор флагов команды view. Без флагов — все false (выводится только текст)
    static bool TryParseViewFlags(string flagsArg, out bool showIndex, out bool showStatus, out bool showDate)
    {
        showIndex = false;
        showStatus = false;
        showDate = false;

        if (string.IsNullOrWhiteSpace(flagsArg))
            return true;

        string[] tokens = flagsArg.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        foreach (string token in tokens)
        {
            // Длинный флаг (--index, --all и т.д.) — превращаем в эквивалентную короткую букву
            if (token.StartsWith("--"))
            {
                string shortFlag = token switch
                {
                    "--index" => "i",
                    "--status" => "s",
                    "--update-date" => "d",
                    "--all" => "a",
                    _ => ""
                };

                if (shortFlag == "")
                {
                    PrintUnknownFlag(token);
                    return false;
                }

                ApplyShortFlag(shortFlag[0], ref showIndex, ref showStatus, ref showDate);
            }
            // Короткий флаг или несколько склеенных (-i, -is, -ids): разбираем по буквам
            else if (token.StartsWith("-") && token.Length > 1)
            {
                foreach (char c in token.Substring(1))
                {
                    if (!ApplyShortFlag(c, ref showIndex, ref showStatus, ref showDate))
                    {
                        PrintUnknownFlag(token);
                        return false;
                    }
                }
            }
            else
            {
                PrintUnknownFlag(token);
                return false;
            }
        }

        return true;
    }

    // Включает нужные переключатели по букве флага. Возвращает false, если буква неизвестна.
    static bool ApplyShortFlag(char flag, ref bool showIndex, ref bool showStatus, ref bool showDate)
    {
        switch (flag)
        {
            case 'i':
                showIndex = true;
                return true;

            case 's':
                showStatus = true;
                return true;

            case 'd':
                showDate = true;
                return true;

            case 'a':
                showIndex = true;
                showStatus = true;
                showDate = true;
                return true;

            default:
                return false;
        }
    }

    static void PrintUnknownFlag(string token)
    {
        Console.WriteLine($"Ошибка: неизвестный флаг \"{token}\". Доступные: --index (-i), --status (-s), --update-date (-d), --all (-a). Короткие флаги можно склеивать: -is, -ids.");
    }

    // ---------- done / read / delete / update ----------

    static void DoneTask(string arg)
    {
        if (!TryGetIndex(arg, out int index))
            return;

        todoList.GetItem(index).MarkDone();
    }

    // Выводит одну задачу целиком через GetFullInfo()
    static void ReadTask(string arg)
    {
        if (!TryGetIndex(arg, out int index))
            return;

        Console.WriteLine($"[{index + 1}] {todoList.GetItem(index).GetFullInfo()}");
    }

    static void DeleteTask(string arg)
    {
        if (!TryGetIndex(arg, out int index))
            return;

        todoList.Delete(index);
    }

    static void UpdateTask(string arg)
    {
        // Разделяем строку на номер и новый текст по первому пробелу
        string[] parts = arg.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 2)
        {
            Console.WriteLine("Ошибка: формат команды — update <номер> <новый текст>");
            return;
        }

        if (!TryGetIndex(parts[0], out int index))
            return;

        todoList.GetItem(index).UpdateText(parts[1].Trim());
    }

    // Переводит введённый номер (с 1) в индекс списка (с 0) через TryParse
    static bool TryGetIndex(string? input, out int index)
    {
        if (int.TryParse(input, out int number) && number >= 1 && number <= todoList.Count)
        {
            index = number - 1;
            return true;
        }

        index = -1;
        Console.WriteLine($"Ошибка: введите номер задачи от 1 до {todoList.Count}.");
        return false;
    }
}