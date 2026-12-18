using System;
using System.Text;

namespace TodoListApp
{
    class Program
    {
        const int InitialCapacity = 2;
        const int ResizeMultiplier = 2;
        const int MaxPreviewLength = 30;

        static string firstName;
        static string lastName;
        static int birthYear;

        static string[] todos = new string[InitialCapacity];
        static bool[] statuses = new bool[InitialCapacity];
        static DateTime[] dates = new DateTime[InitialCapacity];
        static int taskCount = 0;

        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнил Матущенко Илья Станиславович, группа 3831.9");
            ReadUserProfile();

            while (true)
            {
                Console.Write("\nВведите команду: ");
                string input = Console.ReadLine();
                if (input == null) break;
                input = input.Trim();
                if (string.IsNullOrEmpty(input)) continue;

                if (input == "help")
                {
                    ShowHelp();
                }
                else if (input == "profile")
                {
                    ShowProfile();
                }
                else if (input.StartsWith("add"))
                {
                    AddTask(input);
                }
                else if (input.StartsWith("view"))
                {
                    ViewTasks(input);
                }
                else if (input.StartsWith("done"))
                {
                    MarkDone(input);
                }
                else if (input.StartsWith("delete"))
                {
                    DeleteTask(input);
                }
                else if (input.StartsWith("update"))
                {
                    UpdateTask(input);
                }
                else if (input.StartsWith("read"))
                {
                    ReadTask(input);
                }
                else if (input == "exit")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Неизвестная команда");
                }
            }
        }

        static void ReadUserProfile()
        {
            Console.Write("Введите имя: ");
            firstName = Console.ReadLine() ?? "";

            Console.Write("Введите фамилию: ");
            lastName = Console.ReadLine() ?? "";

            while (true)
            {
                Console.Write("Введите год рождения: ");
                string yearInput = Console.ReadLine();
                if (int.TryParse(yearInput, out birthYear))
                {
                    break;
                }
                Console.WriteLine("Введите корректное число");
            }

            int age = DateTime.Now.Year - birthYear;
            Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");
        }

        static void ShowHelp()
        {
            Console.WriteLine("help - список команд");
            Console.WriteLine("profile - данные пользователя");
            Console.WriteLine("add \"текст\" / add -m (--multiline) - добавить задачу");
            Console.WriteLine("view [-i|--index] [-s|--status] [-d|--update-date] [-a|--all] - показать задачи");
            Console.WriteLine("read <idx> - полный текст задачи");
            Console.WriteLine("done <idx> - отметить задачу выполненной");
            Console.WriteLine("delete <idx> - удалить задачу");
            Console.WriteLine("update <idx> \"новый текст\" - обновить задачу");
            Console.WriteLine("exit - выход");
        }

        static void ShowProfile()
        {
            Console.WriteLine($"{firstName} {lastName}, {birthYear}");
        }

        static string ExtractQuotedText(string input)
        {
            if (string.IsNullOrEmpty(input)) return "";
            string[] parts = input.Split('"');
            if (parts.Length >= 2)
            {
                return parts[1];
            }
            string[] sp = input.Split(' ', 2);
            return sp.Length > 1 ? sp[1] : "";
        }

        static void ExpandArrays()
        {
            int newSize = todos.Length * ResizeMultiplier;
            string[] newTodos = new string[newSize];
            bool[] newStatuses = new bool[newSize];
            DateTime[] newDates = new DateTime[newSize];

            for (int i = 0; i < todos.Length; i++)
            {
                newTodos[i] = todos[i];
                newStatuses[i] = statuses[i];
                newDates[i] = dates[i];
            }

            todos = newTodos;
            statuses = newStatuses;
            dates = newDates;
        }

        static void AddTask(string input)
        {
            string[] tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            bool multiline = false;
            for (int i = 1; i < tokens.Length; i++)
            {
                if (tokens[i] == "--multiline" || tokens[i] == "--multi-line" || tokens[i] == "-m")
                {
                    multiline = true;
                }
            }

            string text = "";
            if (multiline)
            {
                Console.WriteLine("Многострочный режим (введите !end для завершения):");
                StringBuilder sb = new StringBuilder();
                bool first = true;
                while (true)
                {
                    Console.Write("> ");
                    string line = Console.ReadLine();
                    if (line == null || line == "!end") break;
                    if (!first) sb.Append('\n');
                    sb.Append(line);
                    first = false;
                }
                text = sb.ToString();
            }
            else
            {
                text = ExtractQuotedText(input);
            }

            if (taskCount >= todos.Length)
            {
                ExpandArrays();
            }
            todos[taskCount] = text;
            statuses[taskCount] = false;
            dates[taskCount] = DateTime.Now;
            taskCount++;
            Console.WriteLine("Задача добавлена");
        }

        static string FormatShortText(string text)
        {
            if (text == null) return "";
            string clean = text.Replace("\r", "").Replace("\n", " ");
            if (clean.Length > MaxPreviewLength)
            {
                return clean.Substring(0, MaxPreviewLength) + "...";
            }
            return clean;
        }

        static void ViewTasks(string input)
        {
            bool showIndex = false;
            bool showStatus = false;
            bool showDate = false;

            string[] tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 1; i < tokens.Length; i++)
            {
                string t = tokens[i];
                if (t == "--index") showIndex = true;
                else if (t == "--status") showStatus = true;
                else if (t == "--update-date") showDate = true;
                else if (t == "--all")
                {
                    showIndex = true;
                    showStatus = true;
                    showDate = true;
                }
                else if (t.StartsWith("-") && !t.StartsWith("--"))
                {
                    for (int j = 1; j < t.Length; j++)
                    {
                        if (t[j] == 'i') showIndex = true;
                        else if (t[j] == 's') showStatus = true;
                        else if (t[j] == 'd') showDate = true;
                        else if (t[j] == 'a')
                        {
                            showIndex = true;
                            showStatus = true;
                            showDate = true;
                        }
                    }
                }
            }

            StringBuilder header = new StringBuilder("|");
            StringBuilder line = new StringBuilder("+");
            if (showIndex)
            {
                header.Append($" {"Индекс",-6} |");
                line.Append("--------+");
            }
            header.Append($" {"Задача",-33} |");
            line.Append("-----------------------------------+");
            if (showStatus)
            {
                header.Append($" {"Статус",-13} |");
                line.Append("---------------+");
            }
            if (showDate)
            {
                header.Append($" {"Дата изменения",-19} |");
                line.Append("---------------------+");
            }

            Console.WriteLine(line.ToString());
            Console.WriteLine(header.ToString());
            Console.WriteLine(line.ToString());

            for (int i = 0; i < taskCount; i++)
            {
                StringBuilder row = new StringBuilder("|");
                if (showIndex)
                {
                    row.Append($" {i,-6} |");
                }
                row.Append($" {FormatShortText(todos[i]),-33} |");
                if (showStatus)
                {
                    string st = statuses[i] ? "выполнена" : "не выполнена";
                    row.Append($" {st,-13} |");
                }
                if (showDate)
                {
                    row.Append($" {dates[i].ToString("yyyy-MM-dd HH:mm:ss"),-19} |");
                }
                Console.WriteLine(row.ToString());
            }

            Console.WriteLine(line.ToString());
        }

        static void MarkDone(string input)
        {
            string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2 || !int.TryParse(parts[1], out int idx))
            {
                Console.WriteLine("Неверный формат команды");
                return;
            }
            if (idx < 0 || idx >= taskCount)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            statuses[idx] = true;
            dates[idx] = DateTime.Now;
            Console.WriteLine("Задача отмечена выполненной");
        }

        static void DeleteTask(string input)
        {
            string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2 || !int.TryParse(parts[1], out int idx))
            {
                Console.WriteLine("Неверный формат команды");
                return;
            }
            if (idx < 0 || idx >= taskCount)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            for (int i = idx; i < taskCount - 1; i++)
            {
                todos[i] = todos[i + 1];
                statuses[i] = statuses[i + 1];
                dates[i] = dates[i + 1];
            }
            taskCount--;
            todos[taskCount] = null;
            statuses[taskCount] = false;
            dates[taskCount] = default;
            Console.WriteLine("Задача удалена");
        }

        static void UpdateTask(string input)
        {
            string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2 || !int.TryParse(parts[1], out int idx))
            {
                Console.WriteLine("Неверный формат команды");
                return;
            }
            if (idx < 0 || idx >= taskCount)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            string newText = ExtractQuotedText(input);
            todos[idx] = newText;
            dates[idx] = DateTime.Now;
            Console.WriteLine("Задача обновлена");
        }

        static void ReadTask(string input)
        {
            string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2 || !int.TryParse(parts[1], out int idx))
            {
                Console.WriteLine("Неверный формат команды");
                return;
            }
            if (idx < 0 || idx >= taskCount)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }
            string st = statuses[idx] ? "выполнена" : "не выполнена";
            Console.WriteLine($"Текст:\n{todos[idx]}");
            Console.WriteLine($"Статус: {st}");
            Console.WriteLine($"Дата изменения: {dates[idx]}");
        }
    }
}
