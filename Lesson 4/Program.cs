using System;
using System.Globalization;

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

                if (input == null)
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
                    HandleView(todos, statuses, dates, count);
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
            Console.WriteLine("  help                       - список команд с кратким описанием");
            Console.WriteLine("  profile                    - данные пользователя (<Имя> <Фамилия>, <Год рождения>)");
            Console.WriteLine("  add \"текст задачи\"         - добавить задачу");
            Console.WriteLine("  view                       - вывести задачи (<индекс> <текст задачи> <сделано/не сделано> <дата>)");
            Console.WriteLine("  done <idx>                 - отметить задачу выполненной");
            Console.WriteLine("  delete <idx>               - удалить задачу по индексу со сдвигом влево");
            Console.WriteLine("  update <idx> \"new_text\"    - обновить текст задачи и дату");
            Console.WriteLine("  exit                       - выход из программы");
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
            string? taskText = ExtractQuotedText(input);
            if (string.IsNullOrWhiteSpace(taskText))
            {
                Console.WriteLine("Ошибка: укажите текст задачи в кавычках. Пример: add \"Купить хлеб\"");
                return;
            }

            if (count == todos.Length)
            {
                EnsureCapacity(ref todos, ref statuses, ref dates, count);
            }

            todos[count] = taskText;
            statuses[count] = false;
            dates[count] = DateTime.Now;
            count++;

            Console.WriteLine("Задача добавлена.");
        }

        static void HandleView(string[] todos, bool[] statuses, DateTime[] dates, int count)
        {
            bool hasTasks = false;

            for (int i = 0; i < count; i++)
            {
                if (!string.IsNullOrWhiteSpace(todos[i]))
                {
                    string statusText = statuses[i] ? "сделано" : "не сделано";
                    string formattedDate = dates[i].ToString(DateFormat, CultureInfo.InvariantCulture);
                    Console.WriteLine($"{i} {todos[i]} {statusText} {formattedDate}");
                    hasTasks = true;
                }
            }

            if (!hasTasks)
            {
                Console.WriteLine("Список задач пуст.");
            }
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