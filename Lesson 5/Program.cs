using System;
using System.Globalization;
using System.Text;

namespace TodoList
{
    internal class Program
    {
        private const int InitialCapacity = 2;
        private const int GrowthFactor = 2;
        private const int DefaultBirthYear = 2000;
        private const string DefaultFirstName = "Имя";
        private const string DefaultLastName = "Фамилия";
        private const string DateFormat = "dd.MM.yyyy HH:mm";
        private const string EndMultilineMarker = "!end";
        private const int MaxPreviewLength = 30;

        [Flags]
        private enum ViewFlags
        {
            None = 0,
            Index = 1 << 0,
            Status = 1 << 1,
            Date = 1 << 2,
            All = Index | Status | Date
        }

        static void Main(string[] args)
        {
            string[] todos = new string[InitialCapacity];
            bool[] statuses = new bool[InitialCapacity];
            DateTime[] dates = new DateTime[InitialCapacity];
            int count = 0;

            while (true)
            {
                Console.Write("> ");
                string? input = Console.ReadLine();

                if (input is null)
                {
                    break;
                }

                string trimmedInput = input.Trim();
                if (trimmedInput.Length == 0)
                {
                    continue;
                }

                string command = GetCommandName(trimmedInput);

                if (command == "exit")
                {
                    break;
                }

                ExecuteCommand(
                    command,
                    trimmedInput,
                    ref todos,
                    ref statuses,
                    ref dates,
                    ref count
                );
            }
        }

        static void ExecuteCommand(
            string command,
            string input,
            ref string[] todos,
            ref bool[] statuses,
            ref DateTime[] dates,
            ref int count)
        {
            switch (command)
            {
                case "help":
                    HandleHelp();
                    break;
                case "profile":
                    HandleProfile();
                    break;
                case "add":
                    HandleAdd(input, ref todos, ref statuses, ref dates, ref count);
                    break;
                case "view":
                    HandleView(input, todos, statuses, dates, count);
                    break;
                case "read":
                    HandleRead(input, todos, statuses, dates, count);
                    break;
                case "done":
                    HandleDone(input, statuses, dates, count);
                    break;
                case "delete":
                    HandleDelete(input, todos, statuses, dates, ref count);
                    break;
                case "update":
                    HandleUpdate(input, todos, dates, count);
                    break;
                default:
                    Console.WriteLine("Неизвестная команда. Введите 'help' для списка команд.");
                    break;
            }
        }

        static void HandleHelp()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("  help                           - список команд с кратким описанием");
            Console.WriteLine("  profile                        - данные пользователя (<Имя> <Фамилия>, <Год рождения>)");
            Console.WriteLine("  add \"текст задачи\"             - добавить задачу в одну строку");
            Console.WriteLine("  add --multiline (-m)           - многострочный ввод задачи до строки !end");
            Console.WriteLine("  view [флаги]                   - вывести задачи (по умолчанию только текст задачи):");
            Console.WriteLine("                                     --index, -i       показать индекс задачи");
            Console.WriteLine("                                     --status, -s      показать статус задачи");
            Console.WriteLine("                                     --update-date, -d показать дату последнего изменения");
            Console.WriteLine("                                     --all, -a         показать все данные");
            Console.WriteLine("                                     флаги можно комбинировать (например: view -is или view -i -s)");
            Console.WriteLine("  read <idx>                     - показать полный текст, статус и дату задачи");
            Console.WriteLine("  done <idx>                     - отметить задачу выполненной и обновить дату");
            Console.WriteLine("  delete <idx>                   - удалить задачу по индексу со сдвигом влево");
            Console.WriteLine("  update <idx> \"new_text\"        - обновить текст задачи и дату");
            Console.WriteLine("  exit                           - выход из программы");
        }

        static void HandleProfile()
        {
            Console.WriteLine($"{DefaultFirstName} {DefaultLastName}, {DefaultBirthYear}");
        }

        static void HandleAdd(
            string input,
            ref string[] todos,
            ref bool[] statuses,
            ref DateTime[] dates,
            ref int count)
        {
            string? taskText;

            if (HasMultilineFlag(input))
            {
                taskText = ReadMultilineTask();
                if (string.IsNullOrWhiteSpace(taskText))
                {
                    Console.WriteLine("Задача не добавлена: текст пуст.");
                    return;
                }
            }
            else
            {
                taskText = ExtractQuotedText(input);
                if (string.IsNullOrWhiteSpace(taskText))
                {
                    Console.WriteLine("Ошибка: укажите текст задачи в кавычках или используйте add --multiline.");
                    return;
                }
            }

            AppendTask(taskText, ref todos, ref statuses, ref dates, ref count);
            Console.WriteLine("Задача добавлена.");
        }

        static bool HasMultilineFlag(string input)
        {
            string[] tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 1; i < tokens.Length; i++)
            {
                string token = tokens[i].ToLower();
                if (token == "--multiline" || token == "-m")
                {
                    return true;
                }

                if (token.StartsWith("-") && !token.StartsWith("--") && token.Length > 1)
                {
                    for (int j = 1; j < token.Length; j++)
                    {
                        if (token[j] == 'm')
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        static string ReadMultilineTask()
        {
            var sb = new StringBuilder();
            Console.WriteLine($"Введите текст задачи построчно. Для завершения введите {EndMultilineMarker}:");

            while (true)
            {
                Console.Write("> ");
                string? line = Console.ReadLine();

                if (line is null)
                {
                    break;
                }

                if (line.Trim() == EndMultilineMarker)
                {
                    break;
                }

                if (sb.Length > 0)
                {
                    sb.Append('\n');
                }

                sb.Append(line);
            }

            return sb.ToString();
        }

        static void HandleView(
            string input,
            string[] todos,
            bool[] statuses,
            DateTime[] dates,
            int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            ViewFlags flags = ParseViewFlags(input);
            bool showIndex = flags.HasFlag(ViewFlags.Index);
            bool showStatus = flags.HasFlag(ViewFlags.Status);
            bool showDate = flags.HasFlag(ViewFlags.Date);

            string[] indexCol = new string[count];
            string[] taskCol = new string[count];
            string[] statusCol = new string[count];
            string[] dateCol = new string[count];
            int visibleRows = 0;

            int maxIdxWidth = "Index".Length;
            int maxTaskWidth = "Task".Length;
            int maxStatusWidth = "Status".Length;
            int maxDateWidth = "Date".Length;

            for (int i = 0; i < count; i++)
            {
                string? rawTodo = todos[i];
                if (string.IsNullOrWhiteSpace(rawTodo))
                {
                    continue;
                }

                string singleLinePreview = rawTodo.Replace("\r\n", " ").Replace("\n", " ");
                string preview = FormatTaskPreview(singleLinePreview, MaxPreviewLength);
                string statusText = statuses[i] ? "выполнена" : "не выполнена";
                string dateText = dates[i].ToString(DateFormat, CultureInfo.InvariantCulture);
                string idxText = i.ToString(CultureInfo.InvariantCulture);

                indexCol[visibleRows] = idxText;
                taskCol[visibleRows] = preview;
                statusCol[visibleRows] = statusText;
                dateCol[visibleRows] = dateText;
                visibleRows++;

                if (showIndex && idxText.Length > maxIdxWidth) maxIdxWidth = idxText.Length;
                if (preview.Length > maxTaskWidth) maxTaskWidth = preview.Length;
                if (showStatus && statusText.Length > maxStatusWidth) maxStatusWidth = statusText.Length;
                if (showDate && dateText.Length > maxDateWidth) maxDateWidth = dateText.Length;
            }

            if (visibleRows == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            PrintTableHeader(showIndex, showStatus, showDate, maxIdxWidth, maxTaskWidth, maxStatusWidth, maxDateWidth);
            PrintTableSeparator(showIndex, showStatus, showDate, maxIdxWidth, maxTaskWidth, maxStatusWidth, maxDateWidth);

            for (int r = 0; r < visibleRows; r++)
            {
                PrintTableRow(
                    showIndex,
                    showStatus,
                    showDate,
                    indexCol[r],
                    taskCol[r],
                    statusCol[r],
                    dateCol[r],
                    maxIdxWidth,
                    maxTaskWidth,
                    maxStatusWidth,
                    maxDateWidth
                );
            }
        }

        static ViewFlags ParseViewFlags(string input)
        {
            ViewFlags result = ViewFlags.None;
            string[] tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            for (int i = 1; i < tokens.Length; i++)
            {
                string token = tokens[i].ToLower();

                if (token == "--index" || token == "-i")
                {
                    result |= ViewFlags.Index;
                }
                else if (token == "--status" || token == "-s")
                {
                    result |= ViewFlags.Status;
                }
                else if (token == "--update-date" || token == "-d")
                {
                    result |= ViewFlags.Date;
                }
                else if (token == "--all" || token == "-a")
                {
                    result |= ViewFlags.All;
                }
                else if (token.StartsWith("-") && !token.StartsWith("--") && token.Length > 1)
                {
                    for (int j = 1; j < token.Length; j++)
                    {
                        char ch = token[j];
                        if (ch == 'i') result |= ViewFlags.Index;
                        else if (ch == 's') result |= ViewFlags.Status;
                        else if (ch == 'd') result |= ViewFlags.Date;
                        else if (ch == 'a') result |= ViewFlags.All;
                    }
                }
            }

            return result;
        }

        static string FormatTaskPreview(string text, int maxLength)
        {
            if (text.Length <= maxLength)
            {
                return text;
            }

            return text.Substring(0, maxLength) + "...";
        }

        static void PrintTableHeader(
            bool showIndex,
            bool showStatus,
            bool showDate,
            int idxW,
            int taskW,
            int statusW,
            int dateW)
        {
            var sb = new StringBuilder();
            if (showIndex) sb.Append($"| {"Index".PadRight(idxW)} ");
            sb.Append($"| {"Task".PadRight(taskW)} ");
            if (showStatus) sb.Append($"| {"Status".PadRight(statusW)} ");
            if (showDate) sb.Append($"| {"Date".PadRight(dateW)} ");
            sb.Append('|');
            Console.WriteLine(sb.ToString());
        }

        static void PrintTableSeparator(
            bool showIndex,
            bool showStatus,
            bool showDate,
            int idxW,
            int taskW,
            int statusW,
            int dateW)
        {
            var sb = new StringBuilder();
            if (showIndex) sb.Append($"|-{new string('-', idxW)}-");
            sb.Append($"|-{new string('-', taskW)}-");
            if (showStatus) sb.Append($"|-{new string('-', statusW)}-");
            if (showDate) sb.Append($"|-{new string('-', dateW)}-");
            sb.Append('|');
            Console.WriteLine(sb.ToString());
        }

        static void PrintTableRow(
            bool showIndex,
            bool showStatus,
            bool showDate,
            string idx,
            string task,
            string status,
            string date,
            int idxW,
            int taskW,
            int statusW,
            int dateW)
        {
            var sb = new StringBuilder();
            if (showIndex) sb.Append($"| {idx.PadRight(idxW)} ");
            sb.Append($"| {task.PadRight(taskW)} ");
            if (showStatus) sb.Append($"| {status.PadRight(statusW)} ");
            if (showDate) sb.Append($"| {date.PadRight(dateW)} ");
            sb.Append('|');
            Console.WriteLine(sb.ToString());
        }

        static void HandleRead(
            string input,
            string[] todos,
            bool[] statuses,
            DateTime[] dates,
            int count)
        {
            if (!TryParseIndex(input, count, out int index))
            {
                Console.WriteLine("Ошибка: укажите корректный индекс задачи. Пример: read 0");
                return;
            }

            string taskText = todos[index] ?? string.Empty;
            string statusText = statuses[index] ? "выполнена" : "не выполнена";
            string formattedDate = dates[index].ToString(DateFormat, CultureInfo.InvariantCulture);

            Console.WriteLine($"Задача #{index}");
            Console.WriteLine($"Статус: {statusText}");
            Console.WriteLine($"Дата последнего изменения: {formattedDate}");
            Console.WriteLine("Текст задачи:");
            Console.WriteLine(taskText);
        }

        static void HandleDone(string input, bool[] statuses, DateTime[] dates, int count)
        {
            if (!TryParseIndex(input, count, out int index))
            {
                Console.WriteLine("Ошибка: укажите корректный индекс задачи. Пример: done 0");
                return;
            }

            statuses[index] = true;
            dates[index] = DateTime.Now;
            Console.WriteLine($"Задача {index} отмечена как выполненная.");
        }

        static void HandleDelete(
            string input,
            string[] todos,
            bool[] statuses,
            DateTime[] dates,
            ref int count)
        {
            if (!TryParseIndex(input, count, out int index))
            {
                Console.WriteLine("Ошибка: укажите корректный индекс задачи. Пример: delete 0");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                todos[i] = todos[i + 1];
                statuses[i] = statuses[i + 1];
                dates[i] = dates[i + 1];
            }

            count--;
            todos[count] = string.Empty;
            statuses[count] = false;
            dates[count] = default;

            Console.WriteLine($"Задача {index} удалена.");
        }

        static void HandleUpdate(string input, string[] todos, DateTime[] dates, int count)
        {
            string[] parts = input.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 3 || !int.TryParse(parts[1], out int index) || index < 0 || index >= count)
            {
                Console.WriteLine("Ошибка: формат команды — update <idx> \"new_text\"");
                return;
            }

            string? newText = ExtractQuotedText(parts[2]);
            if (string.IsNullOrWhiteSpace(newText))
            {
                Console.WriteLine("Ошибка: укажите новый текст задачи в кавычках.");
                return;
            }

            todos[index] = newText;
            dates[index] = DateTime.Now;
            Console.WriteLine($"Задача {index} обновлена.");
        }

        static void AppendTask(
            string taskText,
            ref string[] todos,
            ref bool[] statuses,
            ref DateTime[] dates,
            ref int count)
        {
            if (count == todos.Length)
            {
                EnsureCapacity(ref todos, ref statuses, ref dates, count);
            }

            todos[count] = taskText;
            statuses[count] = false;
            dates[count] = DateTime.Now;
            count++;
        }

        static void EnsureCapacity(
            ref string[] todos,
            ref bool[] statuses,
            ref DateTime[] dates,
            int count)
        {
            int currentLength = todos.Length;
            int newLength = currentLength == 0 ? InitialCapacity : currentLength * GrowthFactor;

            string[] newTodos = new string[newLength];
            bool[] newStatuses = new bool[newLength];
            DateTime[] newDates = new DateTime[newLength];

            for (int i = 0; i < count; i++)
            {
                newTodos[i] = todos[i];
                newStatuses[i] = statuses[i];
                newDates[i] = dates[i];
            }

            todos = newTodos;
            statuses = newStatuses;
            dates = newDates;
        }

        static string GetCommandName(string input)
        {
            string[] parts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            return parts.Length > 0 ? parts[0].ToLower() : string.Empty;
        }

        static bool TryParseIndex(string input, int count, out int index)
        {
            index = -1;
            string[] parts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2)
            {
                return false;
            }

            if (!int.TryParse(parts[1].Trim(), out int parsed) || parsed < 0 || parsed >= count)
            {
                return false;
            }

            index = parsed;
            return true;
        }

        static string? ExtractQuotedText(string input)
        {
            string[] quoteParts = input.Split('"');
            if (quoteParts.Length >= 3 && !string.IsNullOrWhiteSpace(quoteParts[1]))
            {
                return quoteParts[1];
            }

            string[] spaceParts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            if (spaceParts.Length == 2 && !string.IsNullOrWhiteSpace(spaceParts[1]))
            {
                return spaceParts[1].Trim('"');
            }

            return null;
        }
    }
}