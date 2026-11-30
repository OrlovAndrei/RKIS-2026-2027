using System;
using System.Collections.Generic;

class Program
{
    static string name = "";
    static string lastName = "";
    static int yearOfBirth;
    static int year = DateTime.Now.Year;

    // Максимальная длина текста задачи при выводе в view
    const int MaxViewTextLength = 30;

    static List<string> todos = new List<string>();    // тексты задач
    static List<bool> statuses = new List<bool>();     // статусы выполнения
    static List<string> dates = new List<string>();    // даты создания/обновления

    static void Main()
    {
        Console.WriteLine("Работу выполнили Береснев Роман и Кузнецов Александр");

        RegisterUser();
        RunCommandLoop();
    }

    static void RegisterUser()
    {
        Console.Write("Введите свое имя: ");
        name = Console.ReadLine() ?? "";

        Console.Write("Введите свою фамилию: ");
        lastName = Console.ReadLine() ?? "";

        yearOfBirth = ReadYearOfBirth();

        int age = year - yearOfBirth;
        Console.WriteLine($"Добавлен пользователь с именем: {name} {lastName}\nВ возрасте: {age}");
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
                    PrintProfile();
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
        Console.WriteLine("profile — выводит данные пользователя в формате: <Имя> <Фамилия>, <Год рождения>.");
        Console.WriteLine("add \"текст задачи\" — добавляет новую задачу (текст обязательно в кавычках).");
        Console.WriteLine("add --multiline (-m) — многострочный режим: вводите строки, завершение — !end. Все строки сохраняются как одна задача.");
        Console.WriteLine("view — выводит только тексты задач (обрезаются до 30 символов).");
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

    static void PrintProfile()
    {
        Console.WriteLine($"{name} {lastName}, {yearOfBirth}");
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

        // Склеиваем строки через перенос — для хранения это обычная одна строка, индексы/статусы/даты не ломаются
        SaveTask(string.Join("\n", lines));
    }

    // Общая логика добавления: текст + статус + дата в три списка
    static void SaveTask(string task)
    {
        todos.Add(task);
        statuses.Add(false);
        dates.Add(GetTimestamp());
        Console.WriteLine($"Добавлено: {FormatForView(task)}");
    }

    // ---------- view ----------

    static void ViewTasks(string flagsArg)
    {
        if (!TryParseViewFlags(flagsArg, out bool showIndex, out bool showStatus, out bool showDate))
            return;

        if (todos.Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        for (int i = 0; i < todos.Count; i++)
        {
            // Собираем строку из тех частей, которые запросил пользователь
            string line = "";

            if (showIndex)
                line += $"[{i + 1}] ";

            line += FormatForView(todos[i]);

            if (showStatus)
                line += $" | {(statuses[i] ? "Выполнено" : "Не выполнено")}";

            if (showDate)
                line += $" | {dates[i]}";

            Console.WriteLine(line);
        }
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
    // Переключатели только выставляются в true, поэтому повторы (-i -i) и сочетания вроде
    // "--all --index" или "-ai" ничего не дублируют: --all просто включает всё сразу.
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

    // Превращает текст в одну строку (переносы -> пробел) и обрезает до 30 символов
    static string FormatForView(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return "";

        string singleLine = text.Replace("\r\n", " ").Replace("\n", " ");

        if (singleLine.Length > MaxViewTextLength)
            return singleLine.Substring(0, MaxViewTextLength - 3) + "...";

        return singleLine;
    }

    // ---------- done / delete / update / read / update----------

    static void DoneTask(string arg)
    {
        if (!TryGetIndex(arg, out int index))
            return;

        statuses[index] = true;
    }

    // Выводит одну задачу целиком: полный текст (с переносами строк), статус и дату
    static void ReadTask(string arg)
    {
        // Индекс проверяем тем же TryGetIndex, что и в done/delete/update
        if (!TryGetIndex(arg, out int index))
            return;

        Console.WriteLine($"[{index + 1}] {todos[index]}");
        Console.WriteLine($"Статус: {(statuses[index] ? "Выполнено" : "Не выполнено")}");
        Console.WriteLine($"Дата: {dates[index]}");
    }

    static void DeleteTask(string arg)
    {
        if (!TryGetIndex(arg, out int index))
            return;

        // .RemoveAt — метод, который удаляет эл-т и сдвигает все оставшиеся эл-ы влево
        todos.RemoveAt(index);
        statuses.RemoveAt(index);
        dates.RemoveAt(index);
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

        todos[index] = parts[1].Trim();
        dates[index] = GetTimestamp();
    }

    // Переводит введённый номер (с 1) в индекс списка (с 0) через TryParse
    static bool TryGetIndex(string? input, out int index)
    {
        if (int.TryParse(input, out int number) && number >= 1 && number <= todos.Count)
        {
            index = number - 1;
            return true;
        }

        index = -1;
        Console.WriteLine($"Ошибка: введите номер задачи от 1 до {todos.Count}.");
        return false;
    }

    static string GetTimestamp()
    {
        return DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
    }
}
