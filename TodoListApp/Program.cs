using System;
using System.Text;

namespace TodoListApp
{
    internal class Program
    {
        // Константы вместо «магических» значений
        const int InitialCapacity = 2;
        const int GrowthFactor = 2;
        const char CommandSeparator = ' ';
        const char QuoteChar = '"';
        const string StatusDoneText = "сделано";
        const string StatusNotDoneText = "не сделано";
        const string LongFlagPrefix = "--";
        const string ShortFlagPrefix = "-";
        const string MultilinePrompt = "> ";
        const string MultilineEndMarker = "!end";
        const char NewLineChar = '\n';
        const string FlagMultiline = "--multiline";
        const char FlagMultilineShort = 'm';
        const int MaxTextLength = 30;
        const string TextTruncationSuffix = "...";
        const string FlagIndex = "--index";
        const char FlagIndexShort = 'i';
        const string FlagStatus = "--status";
        const char FlagStatusShort = 's';
        const string FlagUpdateDate = "--update-date";
        const char FlagUpdateDateShort = 'd';
        const string FlagAll = "--all";
        const char FlagAllShort = 'a';
        const string IndexHeader = "Индекс";
        const string TextHeader = "Задача";
        const string StatusHeader = "Статус";
        const string DateHeader = "Дата изменения";
        const string ColumnSeparator = " | ";
        const string ReadStatusDoneText = "выполнена";
        const string ReadStatusNotDoneText = "не выполнена";

        const string CommandHelp = "help";
        const string CommandProfile = "profile";
        const string CommandAdd = "add";
        const string CommandView = "view";
        const string CommandDone = "done";
        const string CommandDelete = "delete";
        const string CommandUpdate = "update";
        const string CommandRead = "read";
        const string CommandExit = "exit";

        // Данные пользователя
        static Profile profile;

        // Массивы задач
        static string[] todos = new string[InitialCapacity];
        static bool[] statuses = new bool[InitialCapacity];
        static DateTime[] dates = new DateTime[InitialCapacity];
        static int todosCount = 0;

        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнили Кудрявцев и Гапченко");

            Console.Write("Введите имя: ");
            string firstName = Console.ReadLine() ?? "";

            Console.Write("Введите фамилию: ");
            string lastName = Console.ReadLine() ?? "";

            Console.Write("Введите год рождения: ");
            string birthYearText = Console.ReadLine();

            if (!int.TryParse(birthYearText, out int birthYear))
            {
                Console.WriteLine("Ошибка. Год рождения должен быть числом.");
                return;
            }

            profile = new Profile(firstName, lastName, birthYear);

            int age = DateTime.Now.Year - birthYear;

            Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");

            Console.WriteLine("Введите команду (help — список команд):");

            while (true)
            {
                Console.Write("> ");
                string input = Console.ReadLine();

                if (input == null)
                    break;

                input = input.Trim();
                if (input == "")
                    continue;

                string command = input.Split(CommandSeparator)[0];

                if (command == CommandHelp)
                {
                    ShowHelp();
                }
                else if (command == CommandProfile)
                {
                    ShowProfile();
                }
                else if (command == CommandAdd)
                {
                    AddTask(input);
                }
                else if (command == CommandView)
                {
                    ViewTasks(input);
                }
                else if (command == CommandDone)
                {
                    MarkTaskDone(input);
                }
                else if (command == CommandDelete)
                {
                    DeleteTask(input);
                }
                else if (command == CommandUpdate)
                {
                    UpdateTask(input);
                }
                else if (command == CommandRead)
                {
                    ReadTask(input);
                }
                else if (command == CommandExit)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Неизвестная команда. Введите help.");
                }
            }
        }

        static void ShowHelp()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("help — вывести список команд");
            Console.WriteLine("profile — вывести данные пользователя");
            Console.WriteLine("add \"текст задачи\" — добавить задачу");
            Console.WriteLine("add --multiline (или -m) — добавить многострочную задачу, ввод заканчивается строкой !end");
            Console.WriteLine("view — вывести задачи в виде таблицы, флаги:");
            Console.WriteLine("    --index, -i — показать индекс");
            Console.WriteLine("    --status, -s — показать статус");
            Console.WriteLine("    --update-date, -d — показать дату последнего изменения");
            Console.WriteLine("    --all, -a — показать все данные");
            Console.WriteLine("read <idx> — вывести полный текст задачи, статус и дату изменения");
            Console.WriteLine("done <idx> — отметить задачу выполненной");
            Console.WriteLine("delete <idx> — удалить задачу");
            Console.WriteLine("update <idx> \"новый текст\" — изменить текст задачи");
            Console.WriteLine("exit — завершить программу");
        }

        static void ShowProfile()
        {
            Console.WriteLine(profile.GetInfo());
        }

        static void AddTask(string input)
        {
            // флаги ищем только до текста в кавычках
            int quoteIndex = input.IndexOf(QuoteChar);
            string flagsText = quoteIndex == -1 ? input : input.Substring(0, quoteIndex);

            string taskText;
            if (HasFlag(flagsText, FlagMultiline, FlagMultilineShort))
                taskText = ReadMultilineText();
            else
                taskText = ExtractQuotedText(input);

            if (taskText == null)
            {
                Console.WriteLine("Ошибка. Формат: add \"текст задачи\"");
                return;
            }

            // если места не хватает — создаём массивы в 2 раза длиннее
            if (todosCount == todos.Length)
                ExpandArrays();

            todos[todosCount] = taskText;
            statuses[todosCount] = false;
            dates[todosCount] = DateTime.Now;
            todosCount++;
            Console.WriteLine("Задача добавлена.");
        }

        static void ViewTasks(string input)
        {
            bool showAll = HasFlag(input, FlagAll, FlagAllShort);
            bool showIndex = showAll || HasFlag(input, FlagIndex, FlagIndexShort);
            bool showStatus = showAll || HasFlag(input, FlagStatus, FlagStatusShort);
            bool showDate = showAll || HasFlag(input, FlagUpdateDate, FlagUpdateDateShort);

            // строки таблицы: первая — заголовки
            string[][] rows = new string[todosCount + 1][];
            rows[0] = new string[] { IndexHeader, TextHeader, StatusHeader, DateHeader };

            for (int i = 0; i < todosCount; i++)
            {
                string statusText = statuses[i] ? StatusDoneText : StatusNotDoneText;
                rows[i + 1] = new string[] { i.ToString(), ShortenText(todos[i]), statusText, dates[i].ToString() };
            }

            // какие колонки показывать: индекс, текст, статус, дата
            bool[] visibleColumns = { showIndex, true, showStatus, showDate };

            // ширина каждой колонки — по самой длинной ячейке
            int[] widths = new int[visibleColumns.Length];
            foreach (string[] row in rows)
            {
                for (int column = 0; column < row.Length; column++)
                    widths[column] = Math.Max(widths[column], row[column].Length);
            }

            foreach (string[] row in rows)
            {
                string line = "";

                for (int column = 0; column < row.Length; column++)
                {
                    if (!visibleColumns[column])
                        continue;

                    if (line != "")
                        line += ColumnSeparator;

                    line += row[column].PadRight(widths[column]);
                }

                Console.WriteLine(line);
            }
        }

        static void MarkTaskDone(string input)
        {
            if (!TryGetIndex(input, out int index))
                return;

            statuses[index] = true;
            dates[index] = DateTime.Now;
        }

        static void DeleteTask(string input)
        {
            if (!TryGetIndex(input, out int index))
                return;

            // сдвигаем элементы всех массивов после удаляемого влево на одну позицию
            for (int i = index; i < todosCount - 1; i++)
            {
                todos[i] = todos[i + 1];
                statuses[i] = statuses[i + 1];
                dates[i] = dates[i + 1];
            }

            todosCount--;
        }

        static void UpdateTask(string input)
        {
            if (!TryGetIndex(input, out int index))
                return;

            string newText = ExtractQuotedText(input);
            if (newText == null)
            {
                Console.WriteLine("Ошибка. Формат: update <idx> \"новый текст\"");
                return;
            }

            todos[index] = newText;
            dates[index] = DateTime.Now;
        }

        // Возвращает текст между кавычками или null, если его нет
        static string ExtractQuotedText(string input)
        {
            string[] parts = input.Split(QuoteChar);
            if (parts.Length < 2 || parts[1] == "")
                return null;

            return parts[1];
        }

        // Проверяет, есть ли в команде флаг: длинный (--flag) или короткий (-f, в том числе в комбинации -if)
        static bool HasFlag(string commandText, string longFlag, char shortFlag)
        {
            string[] parts = commandText.Split(CommandSeparator);

            // parts[0] — название команды, флаги идут после него
            for (int i = 1; i < parts.Length; i++)
            {
                string part = parts[i];

                if (part == longFlag)
                    return true;

                if (part.StartsWith(ShortFlagPrefix) && !part.StartsWith(LongFlagPrefix) && part.Contains(shortFlag))
                    return true;
            }

            return false;
        }

        // Читает строки до !end и объединяет их в один текст через \n
        static string ReadMultilineText()
        {
            StringBuilder text = new StringBuilder();
            bool isFirstLine = true;

            while (true)
            {
                Console.Write(MultilinePrompt);
                string line = Console.ReadLine();

                if (line == null || line == MultilineEndMarker)
                    break;

                if (!isFirstLine)
                    text.Append(NewLineChar);

                text.Append(line);
                isFirstLine = false;
            }

            return text.ToString();
        }

        // Заменяет переводы строк пробелами и обрезает текст до MaxTextLength символов
        static string ShortenText(string text)
        {
            if (text == null)
                return "";

            string singleLine = text.Replace(NewLineChar, ' ');
            if (singleLine.Length > MaxTextLength)
                return singleLine.Substring(0, MaxTextLength) + TextTruncationSuffix;

            return singleLine;
        }

        // Берёт индекс из команды (второе слово), проверяет, что это число и что такая задача есть
        static bool TryGetIndex(string input, out int index)
        {
            index = -1;
            string[] parts = input.Split(CommandSeparator);

            if (parts.Length < 2 || !int.TryParse(parts[1], out index))
            {
                Console.WriteLine("Ошибка. Укажите индекс задачи числом.");
                return false;
            }

            if (index < 0 || index >= todosCount)
            {
                Console.WriteLine("Ошибка. Задачи с таким индексом нет.");
                return false;
            }

            return true;
        }

        static void ReadTask(string input)
        {
            if (!TryGetIndex(input, out int index))
                return;

            string statusText = statuses[index] ? ReadStatusDoneText : ReadStatusNotDoneText;

            Console.WriteLine(todos[index]);
            Console.WriteLine($"Статус: {statusText}");
            Console.WriteLine($"Дата последнего изменения: {dates[index]}");
        }

        // Расширение всех массивов синхронно
        static void ExpandArrays()
        {
            int newCapacity = todos.Length * GrowthFactor;

            string[] newTodos = new string[newCapacity];
            bool[] newStatuses = new bool[newCapacity];
            DateTime[] newDates = new DateTime[newCapacity];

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
    }
}
