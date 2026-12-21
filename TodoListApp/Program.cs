using System;
using System.Collections.Generic;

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
            string? input = Console.ReadLine();

            // null — поток ввода закончился; без этой проверки цикл повторялся бы бесконечно
            if (input == null)
            {
                Console.WriteLine("Ввод прерван, завершение работы программы");
                Environment.Exit(0);
            }

            if (int.TryParse(input, out result) && result >= 1900 && result <= year)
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
            string? rawInput = Console.ReadLine();

            // null — поток ввода закончился (Ctrl+D / Ctrl+Z, перенаправленный ввод).
            // Раньше null превращался в "" и цикл крутился бесконечно, печатая "Неизвестная команда".
            if (rawInput == null)
            {
                Console.WriteLine("Ввод прерван, завершение работы программы");
                break;
            }

            string userInput = rawInput.Trim();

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

                // Команды, которым нужны аргументы, но они не указаны
                case "add":
                case "done":
                case "delete":
                case "update":
                case "read":
                    Console.WriteLine($"Ошибка: у команды {userInput} не указаны аргументы. Введите help для примеров.");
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
        Console.WriteLine("update <index> \"новый текст\" — изменяет текст задачи (текст обязательно в кавычках).");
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
        if (TryUnquote(raw, out string task))
        {
            if (string.IsNullOrWhiteSpace(task))
            {
                Console.WriteLine("Ошибка: задача пуста, ничего не добавлено.");
                return;
            }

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

    // Если строка обёрнута в кавычки — возвращает текст без них
    static bool TryUnquote(string raw, out string text)
    {
        if (raw.Length >= 2 && raw.StartsWith("\"") && raw.EndsWith("\""))
        {
            text = raw.Substring(1, raw.Length - 2);
            return true;
        }

        text = "";
        return false;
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

        string fullText = string.Join("\n", lines);

        // Проверяем текст целиком: одни пустые строки — тоже пустая задача
        if (string.IsNullOrWhiteSpace(fullText))
        {
            Console.WriteLine("Ошибка: задача пуста, ничего не добавлено.");
            return;
        }

        SaveTask(fullText);
    }

    // add: создаём объект TodoItem и добавляем его в TodoList
    static void SaveTask(string task)
    {
        TodoItem item = new TodoItem(task);
        todoList.Add(item);
        Console.WriteLine($"Добавлено: {item.GetShortText()}");
    }

    // ---------- view ----------

    // view: разбираем флаги и вызываем TodoList.View()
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

    // done <idx>: GetItem() + MarkDone()
    static void DoneTask(string arg)
    {
        if (!TryGetIndex(arg, out int index))
            return;

        todoList.GetItem(index).MarkDone();
    }

    // read <idx>: GetItem() + GetFullInfo()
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

    // update <idx> "new text": GetItem() + UpdateText()
    static void UpdateTask(string arg)
    {
        // Разделяем строку на номер и новый текст по первому пробелу
        string[] parts = arg.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 2)
        {
            Console.WriteLine("Ошибка: формат команды — update <номер> \"новый текст\"");
            return;
        }

        if (!TryGetIndex(parts[0], out int index))
            return;

        if (!TryUnquote(parts[1].Trim(), out string newText))
        {
            Console.WriteLine("Ошибка: новый текст должен быть в кавычках. Пример: update 1 \"купить молоко\"");
            return;
        }

        if (string.IsNullOrWhiteSpace(newText))
        {
            Console.WriteLine("Ошибка: новый текст задачи не может быть пустым.");
            return;
        }

        todoList.GetItem(index).UpdateText(newText);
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
        if (todoList.Count == 0)
            Console.WriteLine("Ошибка: список задач пуст.");
        else
            Console.WriteLine($"Ошибка: введите номер задачи от 1 до {todoList.Count}.");
        return false;
    }
}