using System;
using System.Text;

namespace TodoList
{
    internal class Program
    {
        private const string EndMultilineMarker = "!end";
        private const string DefaultFirstName = "Имя";
        private const string DefaultLastName = "Фамилия";
        private const int DefaultBirthYear = 2000;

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
            var profile = new Profile(DefaultFirstName, DefaultLastName, DefaultBirthYear);
            var todoList = new TodoList();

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

                ExecuteCommand(command, trimmedInput, todoList, profile);
            }
        }

        static void ExecuteCommand(string command, string input, TodoList todoList, Profile profile)
        {
            switch (command)
            {
                case "help":
                    HandleHelp();
                    break;
                case "profile":
                    HandleProfile(profile);
                    break;
                case "add":
                    HandleAdd(input, todoList);
                    break;
                case "view":
                    HandleView(input, todoList);
                    break;
                case "read":
                    HandleRead(input, todoList);
                    break;
                case "done":
                    HandleDone(input, todoList);
                    break;
                case "delete":
                    HandleDelete(input, todoList);
                    break;
                case "update":
                    HandleUpdate(input, todoList);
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
            Console.WriteLine("  profile                        - данные пользователя (<Имя> <Фамилия>, возраст <N>)");
            Console.WriteLine("  add \"текст задачи\"             - добавить задачу в одну строку");
            Console.WriteLine("  add --multiline (-m)           - многострочный ввод задачи до строки !end");
            Console.WriteLine("  view [флаги]                   - вывести задачи в виде таблицы:");
            Console.WriteLine("                                     --index, -i       показать индекс задачи");
            Console.WriteLine("                                     --status, -s      показать статус задачи");
            Console.WriteLine("                                     --update-date, -d показать дату последнего изменения");
            Console.WriteLine("                                     --all, -a         показать все данные");
            Console.WriteLine("  read <idx>                     - показать полный текст, статус и дату задачи");
            Console.WriteLine("  done <idx>                     - отметить задачу выполненной и обновить дату");
            Console.WriteLine("  delete <idx>                   - удалить задачу по индексу");
            Console.WriteLine("  update <idx> \"new_text\"        - обновить текст задачи и дату");
            Console.WriteLine("  exit                           - выход из программы");
        }

        static void HandleProfile(Profile profile)
        {
            Console.WriteLine(profile.GetInfo());
        }

        static void HandleAdd(string input, TodoList todoList)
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

            var item = new TodoItem(taskText);
            todoList.Add(item);
            Console.WriteLine("Задача добавлена.");
        }

        static void HandleView(string input, TodoList todoList)
        {
            ViewFlags flags = ParseViewFlags(input);
            bool showIndex = flags.HasFlag(ViewFlags.Index);
            bool showDone = flags.HasFlag(ViewFlags.Status);
            bool showDate = flags.HasFlag(ViewFlags.Date);

            todoList.View(showIndex, showDone, showDate);
        }

        static void HandleRead(string input, TodoList todoList)
        {
            if (!TryParseIndex(input, todoList.Count, out int index))
            {
                Console.WriteLine("Ошибка: укажите корректный индекс задачи. Пример: read 0");
                return;
            }

            TodoItem? item = todoList.GetItem(index);
            if (item is null)
            {
                Console.WriteLine("Задача не найдена.");
                return;
            }

            Console.WriteLine($"Задача #{index}");
            Console.WriteLine(item.GetFullInfo());
        }

        static void HandleDone(string input, TodoList todoList)
        {
            if (!TryParseIndex(input, todoList.Count, out int index))
            {
                Console.WriteLine("Ошибка: укажите корректный индекс задачи. Пример: done 0");
                return;
            }

            TodoItem? item = todoList.GetItem(index);
            if (item is null)
            {
                Console.WriteLine("Задача не найдена.");
                return;
            }

            item.MarkDone();
            Console.WriteLine($"Задача {index} отмечена как выполненная.");
        }

        static void HandleDelete(string input, TodoList todoList)
        {
            if (!TryParseIndex(input, todoList.Count, out int index))
            {
                Console.WriteLine("Ошибка: укажите корректный индекс задачи. Пример: delete 0");
                return;
            }

            if (todoList.Delete(index))
            {
                Console.WriteLine($"Задача {index} удалена.");
            }
            else
            {
                Console.WriteLine("Не удалось удалить задачу.");
            }
        }

        static void HandleUpdate(string input, TodoList todoList)
        {
            string[] parts = input.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 3 || !int.TryParse(parts[1], out int index) || index < 0 || index >= todoList.Count)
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

            TodoItem? item = todoList.GetItem(index);
            if (item is null)
            {
                Console.WriteLine("Задача не найдена.");
                return;
            }

            item.UpdateText(newText);
            Console.WriteLine($"Задача {index} обновлена.");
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