using System;
using System.Globalization;

namespace TodoListApp
{
    class Program
    {
        private const int InitialTodoCapacity = 2;
        private const int TodoCapacityGrowthFactor = 2;
        private const int FirstArrayIndex = 0;
        private const int MaximumCommandParts = 2;
        private const int CommandNamePartIndex = 0;
        private const int TaskArgumentPartIndex = 1;
        private const int TaskIndexPartIndex = 0;
        private const int TaskTextPartIndex = 1;
        private const int QuoteLength = 1;
        private const int MinimumQuotedTaskLength = QuoteLength * 2;
        private const int NotFoundIndex = -1;
        private const char CommandSeparator = ' ';
        private const char QuoteCharacter = '"';
        private const string CompletedStatusText = "сделано";
        private const string PendingStatusText = "не сделано";
        private const string DateDisplayFormat = "yyyy-MM-dd HH:mm:ss";
        private const string MissingBirthYearDefault = "0";
        private const string HelpCommand = "help";
        private const string ProfileCommand = "profile";
        private const string AddCommand = "add";
        private const string ViewCommand = "view";
        private const string DoneCommand = "done";
        private const string DeleteCommand = "delete";
        private const string UpdateCommand = "update";
        private const string ExitCommand = "exit";

        static void Main()
        {
            Console.WriteLine("Практическую работу выполнили: Нефедьев и Калиновский");
            Console.WriteLine();

            UserProfile userProfile = ReadUserProfile();
            PrintUserAddedMessage(userProfile);
            string[] todos = new string[InitialTodoCapacity];
            bool[] statuses = new bool[InitialTodoCapacity];
            DateTime[] dates = new DateTime[InitialTodoCapacity];
            RunCommandLoop(todos, statuses, dates, userProfile);
        }

        private static UserProfile ReadUserProfile()
        {
            string firstName = ReadInput("Введите имя: ");
            string lastName = ReadInput("Введите фамилию: ");
            string birthYearInput = ReadInput("Введите год рождения: ");
            int birthYear = int.Parse(birthYearInput ?? MissingBirthYearDefault);

            return new UserProfile(firstName, lastName, birthYear);
        }

        private static string ReadInput(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine();
        }

        private static void PrintUserAddedMessage(UserProfile userProfile)
        {
            int age = DateTime.Now.Year - userProfile.BirthYear;
            Console.WriteLine($"Добавлен пользователь {userProfile.FirstName} {userProfile.LastName}, возраст {age}");
        }

        private static void RunCommandLoop(
            string[] todos,
            bool[] statuses,
            DateTime[] dates,
            UserProfile userProfile)
        {
            while (true)
            {
                Console.Write("Введите команду (exit для выхода): ");
                string input = Console.ReadLine();
                if (input == null)
                {
                    return;
                }

                string[] commandParts = SplitCommand(input);
                if (commandParts.Length == 0)
                {
                    continue;
                }

                if (!ProcessCommand(commandParts, ref todos, ref statuses, ref dates, userProfile))
                {
                    return;
                }
            }
        }

        private static string[] SplitCommand(string input)
        {
            return input.Trim().Split(
                new[] { CommandSeparator },
                MaximumCommandParts,
                StringSplitOptions.RemoveEmptyEntries);
        }

        private static bool ProcessCommand(
            string[] commandParts,
            ref string[] todos,
            ref bool[] statuses,
            ref DateTime[] dates,
            UserProfile userProfile)
        {
            string commandName = commandParts[CommandNamePartIndex].ToLowerInvariant();

            switch (commandName)
            {
                case HelpCommand:
                    ShowHelp();
                    return true;
                case ProfileCommand:
                    ShowProfile(userProfile);
                    return true;
                case AddCommand:
                    AddTodo(ref todos, ref statuses, ref dates, commandParts);
                    return true;
                case ViewCommand:
                    ShowTodos(todos, statuses, dates);
                    return true;
                case DoneCommand:
                    MarkTodoDone(todos, statuses, dates, commandParts);
                    return true;
                case DeleteCommand:
                    DeleteTodo(todos, statuses, dates, commandParts);
                    return true;
                case UpdateCommand:
                    UpdateTodo(todos, dates, commandParts);
                    return true;
                case ExitCommand:
                    return HandleExitCommand();
                default:
                    Console.WriteLine("Неизвестная команда. Введите help для списка команд.");
                    return true;
            }
        }

        private static void ShowHelp()
        {
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("help — показать список команд");
            Console.WriteLine("profile — показать данные пользователя");
            Console.WriteLine("add \"текст задачи\" — добавить задачу");
            Console.WriteLine("view — показать все задачи");
            Console.WriteLine("done <idx> — отметить задачу выполненной");
            Console.WriteLine("delete <idx> — удалить задачу");
            Console.WriteLine("update <idx> \"new_text\" — изменить текст задачи");
            Console.WriteLine("exit — завершить программу");
        }

        private static void ShowProfile(UserProfile userProfile)
        {
            Console.WriteLine($"{userProfile.FirstName} {userProfile.LastName}, {userProfile.BirthYear}");
        }

        private static void AddTodo(
            ref string[] todos,
            ref bool[] statuses,
            ref DateTime[] dates,
            string[] commandParts)
        {
            if (commandParts.Length <= TaskArgumentPartIndex
                || !TryExtractQuotedTask(commandParts[TaskArgumentPartIndex], out string task))
            {
                Console.WriteLine("Формат команды: add \"текст задачи\"");
                return;
            }

            if (string.IsNullOrWhiteSpace(task))
            {
                Console.WriteLine("Текст задачи не должен быть пустым.");
                return;
            }

            int emptyIndex = FindEmptyTodoIndex(todos);
            if (emptyIndex == NotFoundIndex)
            {
                int previousCapacity = todos.Length;
                ExpandTodoArrays(ref todos, ref statuses, ref dates);
                emptyIndex = previousCapacity;
            }

            todos[emptyIndex] = task;
            statuses[emptyIndex] = false;
            dates[emptyIndex] = DateTime.Now;
            Console.WriteLine("Задача добавлена.");
        }

        private static bool TryExtractQuotedTask(string taskArgument, out string task)
        {
            task = string.Empty;
            taskArgument = taskArgument.Trim();
            if (taskArgument.Length < MinimumQuotedTaskLength
                || taskArgument[0] != QuoteCharacter
                || taskArgument[taskArgument.Length - QuoteLength] != QuoteCharacter)
            {
                return false;
            }

            task = taskArgument.Substring(
                QuoteLength,
                taskArgument.Length - MinimumQuotedTaskLength);
            return true;
        }

        private static void MarkTodoDone(
            string[] todos,
            bool[] statuses,
            DateTime[] dates,
            string[] commandParts)
        {
            if (!TryGetTaskIndexArgument(commandParts, DoneCommand, out int taskIndex))
            {
                return;
            }

            if (!IsValidTaskIndex(todos, taskIndex))
            {
                Console.WriteLine("Задача с таким индексом не найдена.");
                return;
            }

            statuses[taskIndex] = true;
            dates[taskIndex] = DateTime.Now;
            Console.WriteLine("Задача отмечена выполненной.");
        }

        private static void DeleteTodo(
            string[] todos,
            bool[] statuses,
            DateTime[] dates,
            string[] commandParts)
        {
            if (!TryGetTaskIndexArgument(commandParts, DeleteCommand, out int taskIndex))
            {
                return;
            }

            if (!IsValidTaskIndex(todos, taskIndex))
            {
                Console.WriteLine("Задача с таким индексом не найдена.");
                return;
            }

            int lastIndex = todos.Length - 1;
            for (int index = taskIndex; index < lastIndex; index++)
            {
                todos[index] = todos[index + 1];
                statuses[index] = statuses[index + 1];
                dates[index] = dates[index + 1];
            }

            todos[lastIndex] = string.Empty;
            statuses[lastIndex] = false;
            dates[lastIndex] = default(DateTime);
            Console.WriteLine("Задача удалена.");
        }

        private static void UpdateTodo(string[] todos, DateTime[] dates, string[] commandParts)
        {
            if (commandParts.Length <= TaskArgumentPartIndex)
            {
                Console.WriteLine("Формат команды: update <idx> \"new_text\"");
                return;
            }

            string[] updateArguments = commandParts[TaskArgumentPartIndex].Split(
                new[] { CommandSeparator },
                MaximumCommandParts,
                StringSplitOptions.RemoveEmptyEntries);

            if (updateArguments.Length < MaximumCommandParts
                || !int.TryParse(updateArguments[TaskIndexPartIndex], out int taskIndex))
            {
                Console.WriteLine("Формат команды: update <idx> \"new_text\"");
                return;
            }

            if (!IsValidTaskIndex(todos, taskIndex))
            {
                Console.WriteLine("Задача с таким индексом не найдена.");
                return;
            }

            if (!TryExtractQuotedTask(updateArguments[TaskTextPartIndex], out string updatedTask)
                || string.IsNullOrWhiteSpace(updatedTask))
            {
                Console.WriteLine("Формат команды: update <idx> \"new_text\"");
                return;
            }

            todos[taskIndex] = updatedTask;
            dates[taskIndex] = DateTime.Now;
            Console.WriteLine("Задача обновлена.");
        }

        private static bool TryGetTaskIndexArgument(string[] commandParts, string commandName, out int taskIndex)
        {
            taskIndex = NotFoundIndex;
            if (commandParts.Length <= TaskArgumentPartIndex
                || !int.TryParse(commandParts[TaskArgumentPartIndex], out taskIndex))
            {
                Console.WriteLine($"Формат команды: {commandName} <idx>");
                return false;
            }

            return true;
        }

        private static bool IsValidTaskIndex(string[] todos, int taskIndex)
        {
            return taskIndex >= FirstArrayIndex
                && taskIndex < todos.Length
                && !string.IsNullOrEmpty(todos[taskIndex]);
        }

        private static int FindEmptyTodoIndex(string[] todos)
        {
            for (int index = FirstArrayIndex; index < todos.Length; index++)
            {
                if (string.IsNullOrEmpty(todos[index]))
                {
                    return index;
                }
            }

            return NotFoundIndex;
        }

        private static void ExpandTodoArrays(ref string[] todos, ref bool[] statuses, ref DateTime[] dates)
        {
            int expandedCapacity = todos.Length * TodoCapacityGrowthFactor;
            string[] expandedTodos = new string[expandedCapacity];
            bool[] expandedStatuses = new bool[expandedCapacity];
            DateTime[] expandedDates = new DateTime[expandedCapacity];

            for (int index = FirstArrayIndex; index < todos.Length; index++)
            {
                expandedTodos[index] = todos[index];
                expandedStatuses[index] = statuses[index];
                expandedDates[index] = dates[index];
            }

            todos = expandedTodos;
            statuses = expandedStatuses;
            dates = expandedDates;
        }

        private static void ShowTodos(string[] todos, bool[] statuses, DateTime[] dates)
        {
            bool hasTodos = false;
            for (int index = FirstArrayIndex; index < todos.Length; index++)
            {
                if (!string.IsNullOrEmpty(todos[index]))
                {
                    string statusText = statuses[index] ? CompletedStatusText : PendingStatusText;
                    string formattedDate = dates[index].ToString(DateDisplayFormat, CultureInfo.InvariantCulture);
                    Console.WriteLine($"{index} {todos[index]} {statusText} {formattedDate}");
                    hasTodos = true;
                }
            }

            if (!hasTodos)
            {
                Console.WriteLine("Задач пока нет.");
            }
        }

        private static bool HandleExitCommand()
        {
            return false;
        }

        private sealed class UserProfile
        {
            public string FirstName { get; private set; }
            public string LastName { get; private set; }
            public int BirthYear { get; private set; }

            public UserProfile(string firstName, string lastName, int birthYear)
            {
                FirstName = firstName;
                LastName = lastName;
                BirthYear = birthYear;
            }
        }
    }
}
