using System;

namespace TodoListApp
{
    class Program
    {
        const int CurrentYear = 2026;
        const int InitialCapacity = 2;
        const int GrowthFactor = 2;

        const string HelpCommand = "help";
        const string ProfileCommand = "profile";
        const string ViewCommand = "view";
        const string ExitCommand = "exit";
        const string AddPrefix = "add ";
        const string ReadPrefix = "read ";
        const string DonePrefix = "done ";
        const string DeletePrefix = "delete ";
        const string UpdatePrefix = "update ";
        const char TextQuote = '"';

        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнили Сотник и Шпак");
            Console.WriteLine("Введите своё имя пожалуйста: ");
            string? name = Console.ReadLine();
            if (name == null)
                return;
            Console.WriteLine("Введите свою фамилию пожалуйста: ");
            string? surname = Console.ReadLine();
            if (surname == null)
                return;
            Console.WriteLine("Введите свой год рождения пожалуйста: ");
            int birthYear;
            while (true)
            {
                string? yearText = Console.ReadLine();
                if (yearText == null)
                    return;

                if (int.TryParse(yearText, out birthYear))
                    break;

                Console.WriteLine("Введите год рождения числом: ");
            }
            Console.WriteLine($"Добавлен пользователь: {name} {surname} возраст: {CurrentYear - birthYear}");

            string[] todos = new string[InitialCapacity];
            bool[] statuses = new bool[InitialCapacity];
            DateTime[] dates = new DateTime[InitialCapacity];
            int count = 0;

            while (true)
            {
                Console.WriteLine("Команды: profile, add, view, read, done, delete, update, help, exit");
                string? command = Console.ReadLine();
                if (command == null)
                    break;

                if (command == HelpCommand)
                    ShowHelp();
                else if (command == ProfileCommand)
                    ShowProfile(name, surname, birthYear);
                else if (command.StartsWith(AddPrefix))
                    AddTask(command, ref todos, ref statuses, ref dates, ref count);
                else if (command == ViewCommand || command.StartsWith(ViewCommand + " "))
                    ViewTasks(command, todos, statuses, dates, count);
                else if (command.StartsWith(ReadPrefix))
                    ReadTask(command, todos, statuses, dates, count);
                else if (command.StartsWith(DonePrefix))
                    DoneTask(command, statuses, dates, count);
                else if (command.StartsWith(DeletePrefix))
                    DeleteTask(command, todos, statuses, dates, ref count);
                else if (command.StartsWith(UpdatePrefix))
                    UpdateTask(command, todos, dates, count);
                else if (command == ExitCommand)
                {
                    Exit();
                    break;
                }
            }
        }

        static bool HasFlag(string flags, string longFlag, char shortFlag)
        {
            string[] parts = flags.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (string part in parts)
            {
                if (part == longFlag)
                    return true;

                if (part.StartsWith("-") && !part.StartsWith("--")
                    && part.Substring(1).Contains(shortFlag))
                {
                    return true;
                }
            }

            return false;
        }

        static void ShowHelp()
        {
            Console.WriteLine("profile - выводит данные пользователя");
            Console.WriteLine("add \"текст\" - добавляет однострочную задачу");
            Console.WriteLine("add --multiline или add -m - вводит строки до !end");
            Console.WriteLine("view - показывает только текст задач");
            Console.WriteLine("  --index, -i - номер задачи");
            Console.WriteLine("  --status, -s - статус задачи");
            Console.WriteLine("  --update-date, -d - дата последнего изменения");
            Console.WriteLine("  --all, -a - все колонки");
            Console.WriteLine("  Флаги можно объединять: view -i -s или view -is");
            Console.WriteLine("read <номер> - показывает полный текст, статус и дату");
            Console.WriteLine("done <номер> - отмечает задачу выполненной");
            Console.WriteLine("delete <номер> - удаляет задачу");
            Console.WriteLine("update <номер> \"новый текст\" - изменяет задачу");
            Console.WriteLine("help - выводит список команд");
            Console.WriteLine("exit - завершает программу");
        }

        static void ShowProfile(string name, string surname, int birthYear)
        {
            Console.WriteLine($"Имя: {name}");
            Console.WriteLine($"Фамилия: {surname}");
            Console.WriteLine($"Год: {birthYear}");
        }

        static void AddTask(string command, ref string[] todos, ref bool[] statuses,
                            ref DateTime[] dates, ref int count)
        {
            const string MultilineFlag = "--multiline";
            const char ShortMultilineFlag = 'm';
            const string EndOfTask = "!end";

            string arguments = command.Substring(AddPrefix.Length).Trim();
            string task;

            if (arguments.StartsWith("-") && HasFlag(arguments, MultilineFlag, ShortMultilineFlag))
            {
                var text = new System.Text.StringBuilder();
                bool firstLine = true;

                while (true)
                {
                    Console.Write("> ");
                    string? line = Console.ReadLine();

                    if (line == null)
                        return;

                    if (line == EndOfTask)
                        break;

                    if (!firstLine)
                        text.Append('\n');

                    text.Append(line);
                    firstLine = false;
                }

                task = text.ToString();
            }
            else
            {
                string[] parts = arguments.Split(TextQuote);
                if (parts.Length < 3)
                {
                    Console.WriteLine("Используй: add \"текст\" или add -m");
                    return;
                }

                task = parts[1];
            }

            if (count == todos.Length)
                ExpandArrays(ref todos, ref statuses, ref dates);

            todos[count] = task;
            statuses[count] = false;
            dates[count] = DateTime.Now;
            count++;
            Console.WriteLine("Задача добавлена");
        }

        static void ViewTasks(string command, string[] todos, bool[] statuses,
                              DateTime[] dates, int count)
        {
            const int PreviewLength = 30;
            const int TaskWidth = 33;
            const int IndexWidth = 6;
            const int StatusWidth = 12;
            const int DateWidth = 16;

            string flags = command.Substring(ViewCommand.Length).Trim();
            bool showAll = HasFlag(flags, "--all", 'a');
            bool showIndex = showAll || HasFlag(flags, "--index", 'i');
            bool showStatus = showAll || HasFlag(flags, "--status", 's');
            bool showDate = showAll || HasFlag(flags, "--update-date", 'd');

            string header = "";
            if (showIndex)
                header += $"{"Индекс",-IndexWidth} | ";

            header += $"{"Задача",-TaskWidth}";

            if (showStatus)
                header += $" | {"Статус",-StatusWidth}";
            if (showDate)
                header += $" | {"Дата изменения",-DateWidth}";

            Console.WriteLine(header);
            Console.WriteLine(new string('-', header.Length));

            for (int i = 0; i < count; i++)
            {
                string preview = todos[i].Replace('\r', ' ').Replace('\n', ' ');
                if (preview.Length > PreviewLength)
                    preview = preview.Substring(0, PreviewLength) + "...";

                string row = "";
                if (showIndex)
                    row += $"{i,-IndexWidth} | ";

                row += $"{preview,-TaskWidth}";

                if (showStatus)
                {
                    string status = statuses[i] ? "сделано" : "не сделано";
                    row += $" | {status,-StatusWidth}";
                }

                if (showDate)
                    row += $" | {dates[i],-DateWidth:dd.MM.yyyy HH:mm}";

                Console.WriteLine(row);
            }
        }

        static void ReadTask(string command, string[] todos, bool[] statuses,
                             DateTime[] dates, int count)
        {
            if (!int.TryParse(command.Substring(ReadPrefix.Length), out int index)
                || index < 0 || index >= count)
            {
                Console.WriteLine("Нет задачи с таким номером");
                return;
            }

            string status = statuses[index] ? "выполнена" : "не выполнена";
            Console.WriteLine(todos[index]);
            Console.WriteLine($"Статус: {status}");
            Console.WriteLine($"Дата последнего изменения: {dates[index]:dd.MM.yyyy HH:mm}");
        }

        static void DoneTask(string command, bool[] statuses, DateTime[] dates, int count)
        {
            if (!int.TryParse(command.Substring(DonePrefix.Length), out int index)
                || index < 0 || index >= count)
            {
                Console.WriteLine("Нет задачи с таким номером");
                return;
            }
            statuses[index] = true;
            dates[index] = DateTime.Now;
            Console.WriteLine("Задача выполнена");
        }

        static void DeleteTask(string command, string[] todos, bool[] statuses,
                               DateTime[] dates, ref int count)
        {
            if (!int.TryParse(command.Substring(DeletePrefix.Length), out int index)
                || index < 0 || index >= count)
            {
                Console.WriteLine("Нет задачи с таким номером");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                todos[i] = todos[i + 1];
                statuses[i] = statuses[i + 1];
                dates[i] = dates[i + 1];
            }

            count--;
            Console.WriteLine("Задача удалена");
        }

        static void UpdateTask(string command, string[] todos, DateTime[] dates, int count)
        {
            string[] parts = command.Split(TextQuote);
            if (parts.Length < 3)
            {
                Console.WriteLine("Используй: update <номер> \"новый текст\"");
                return;
            }

            if (!int.TryParse(parts[0].Substring(UpdatePrefix.Length), out int index)
                || index < 0 || index >= count)
            {
                Console.WriteLine("Нет задачи с таким номером");
                return;
            }
            todos[index] = parts[1];
            dates[index] = DateTime.Now;
            Console.WriteLine("Задача обновлена");
        }

        static void Exit()
        {
            Console.WriteLine("Программа завершена");
        }

        static void ExpandArrays(ref string[] todos, ref bool[] statuses, ref DateTime[] dates)
        {
            int newCapacity = todos.Length * GrowthFactor;
            Array.Resize(ref todos, newCapacity);
            Array.Resize(ref statuses, newCapacity);
            Array.Resize(ref dates, newCapacity);
        }
    }
}