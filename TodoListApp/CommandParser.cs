using System;

namespace TodoListApp
{
    internal static class CommandParser
    {
        private static ICommand ParseStatus(string argsString, TodoList todoList)
        {
            string[] parts = argsString.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
    
            if (parts.Length < 2)
            {
                Console.WriteLine("Использование: status <номер> <статус>");
                Console.WriteLine("Статусы: notstarted, inprogress, completed, postponed, failed");
                return null;
            }

            if (!TryParseIndex(parts[0], todoList, out int index))
            {
                return null;
            }

            if (!Enum.TryParse<TodoStatus>(parts[1], true, out TodoStatus status))
            {
                Console.WriteLine($"Неизвестный статус: {parts[1]}");
                Console.WriteLine("Допустимые значения: notstarted, inprogress, completed, postponed, failed");
                return null;
            }

            return new StatusCommand
            {
                Index = index,
                NewStatus = status,
                List = todoList
            };
        }

        public static ICommand Parse(string inputString, TodoList todoList, Profile profile)
        {
            if (string.IsNullOrWhiteSpace(inputString)) return null;

            string[] parts = inputString.Trim()
                .Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            string command = parts[0].ToLower();
            string argsString = parts.Length > 1 ? parts[1] : "";

            switch (command)
            {
                case "exit":    return new ExitCommand();
                case "help":    return new HelpCommand();
                case "profile": return new ProfileCommand { Profile = profile };
                case "add":     return ParseAdd(argsString, todoList);
                case "view":    return ParseView(argsString, todoList);
                case "read":    return ParseRead(argsString, todoList);
                case "done":    return ParseDone(argsString, todoList);
                case "delete":  return ParseDelete(argsString, todoList);
                case "update":  return ParseUpdate(argsString, todoList);
                case "status":  return ParseStatus(argsString, todoList);
                default:
                    Console.WriteLine("Неизвестная команда. Введите help");
                    return null;
            }
        }

        private static ICommand ParseAdd(string argsString, TodoList todoList)
        {
            bool isMultiline = argsString.Contains("-m") || argsString.Contains("--multiline");
            string text = argsString
                .Replace("-m", "")
                .Replace("--multiline", "")
                .Trim()
                .Trim('"');

            return new AddCommand
            {
                IsMultiline = isMultiline,
                Text = text,
                List = todoList
            };
        }

        private static ICommand ParseView(string argsString, TodoList todoList)
        {
            bool all = HasFlag(argsString, "a", "--all");
            return new ViewCommand
            {
                ShowIndex  = all || HasFlag(argsString, "i", "--index"),
                ShowStatus = all || HasFlag(argsString, "s", "--status"),
                ShowDate   = all || HasFlag(argsString, "d", "--update-date"),
                List   = todoList
            };
        }

        private static ICommand ParseRead(string argsString, TodoList todoList)
        {
            if (!TryParseIndex(argsString, todoList, out int index)) return null;
            return new ReadCommand { Index = index, List = todoList };
        }

        private static ICommand ParseDone(string argsString, TodoList todoList)
        {
            if (!TryParseIndex(argsString, todoList, out int index)) return null;
            return new DoneCommand { Index = index, List = todoList };
        }

        private static ICommand ParseDelete(string argsString, TodoList todoList)
        {
            if (!TryParseIndex(argsString, todoList, out int index)) return null;
            return new DeleteCommand { Index = index, List = todoList };
        }

        private static ICommand ParseUpdate(string argsString, TodoList todoList)
        {
            string[] parts = argsString.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2)
            {
                Console.WriteLine("Укажите номер задачи и новый текст");
                return null;
            }
            if (!TryParseIndex(parts[0], todoList, out int index)) return null;

            return new UpdateCommand
            {
                Index = index,
                NewText = parts[1].Trim('"'),
                List = todoList
            };
        }

        private static bool TryParseIndex(string argsString, TodoList list, out int index)
        {
            index = -1;
            if (!int.TryParse(argsString.Trim(), out int number))
            {
                Console.WriteLine("Номер задачи должен быть числом");
                return false;
            }
            index = number - 1;
            if (list.GetItem(index) == null)
            {
                return false;
            }
            return true;
        }

        private static bool HasFlag(string argsString, string shortName, string longName)
        {
            if (argsString.Contains(longName)) return true;

            string[] words = argsString.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (string word in words)
            {
                if (word.StartsWith("-") && !word.StartsWith("--") && word.Contains(shortName))
                    return true;
            }
            return false;
        }
    }
}