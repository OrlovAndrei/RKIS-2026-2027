using System;

namespace TodoListApp
{
    internal static class CommandParser
    {
        private const char CommandSeparator = ' ';
        private const char QuoteChar = '"';
        private const string LongFlagPrefix = "--";
        private const string ShortFlagPrefix = "-";

        private const string CommandHelp = "help";
        private const string CommandProfile = "profile";
        private const string CommandAdd = "add";
        private const string CommandView = "view";
        private const string CommandDone = "done";
        private const string CommandDelete = "delete";
        private const string CommandUpdate = "update";
        private const string CommandRead = "read";
        private const string CommandStatus = "status";
        private const string CommandExit = "exit";

        private const string FlagMultiline = "--multiline";
        private const char FlagMultilineShort = 'm';
        private const string FlagIndex = "--index";
        private const char FlagIndexShort = 'i';
        private const string FlagStatus = "--status";
        private const char FlagStatusShort = 's';
        private const string FlagUpdateDate = "--update-date";
        private const char FlagUpdateDateShort = 'd';
        private const string FlagAll = "--all";
        private const char FlagAllShort = 'a';

        private const string UnknownCommandMessage = "Неизвестная команда. Введите help.";
        private const string AddFormatMessage = "Ошибка. Формат: add \"текст задачи\"";
        private const string UpdateFormatMessage = "Ошибка. Формат: update <idx> \"новый текст\"";
        private const string IndexErrorMessage = "Ошибка. Укажите индекс задачи числом.";
        private const string StatusFormatMessage = "Ошибка. Формат: status <idx> <статус>. Статусы: notstarted, inprogress, completed, postponed, failed";

        // Определяет команду по введённой строке и создаёт соответствующий объект
        public static ICommand Parse(string inputString, TodoList todoList, Profile profile, string todoFilePath)
        {
            string command = inputString.Split(CommandSeparator)[0];

            if (command == CommandHelp)
                return new HelpCommand();

            if (command == CommandProfile)
                return new ProfileCommand { Profile = profile };

            if (command == CommandAdd)
                return ParseAdd(inputString, todoList, todoFilePath);

            if (command == CommandView)
                return ParseView(inputString, todoList);

            if (command == CommandDone)
                return ParseDone(inputString, todoList, todoFilePath);

            if (command == CommandDelete)
                return ParseDelete(inputString, todoList, todoFilePath);

            if (command == CommandUpdate)
                return ParseUpdate(inputString, todoList, todoFilePath);

            if (command == CommandRead)
                return ParseRead(inputString, todoList);

            if (command == CommandStatus)
                return ParseStatus(inputString, todoList, todoFilePath);

            if (command == CommandExit)
                return new ExitCommand();

            return new ErrorCommand { Message = UnknownCommandMessage };
        }

        private static ICommand ParseAdd(string inputString, TodoList todoList, string todoFilePath)
        {
            // флаги ищем только до текста в кавычках
            int quoteIndex = inputString.IndexOf(QuoteChar);
            string flagsText = quoteIndex == -1 ? inputString : inputString.Substring(0, quoteIndex);

            bool isMultiline = HasFlag(flagsText, FlagMultiline, FlagMultilineShort);
            string text = null;

            if (!isMultiline)
            {
                text = ExtractQuotedText(inputString);
                if (text == null)
                    return new ErrorCommand { Message = AddFormatMessage };
            }

            return new AddCommand { TodoList = todoList, TodoFilePath = todoFilePath, IsMultiline = isMultiline, Text = text };
        }

        private static ICommand ParseView(string inputString, TodoList todoList)
        {
            bool showAll = HasFlag(inputString, FlagAll, FlagAllShort);

            return new ViewCommand
            {
                TodoList = todoList,
                ShowIndex = showAll || HasFlag(inputString, FlagIndex, FlagIndexShort),
                ShowStatus = showAll || HasFlag(inputString, FlagStatus, FlagStatusShort),
                ShowDate = showAll || HasFlag(inputString, FlagUpdateDate, FlagUpdateDateShort)
            };
        }

        private static ICommand ParseDone(string inputString, TodoList todoList, string todoFilePath)
        {
            if (!TryParseIndex(inputString, out int index))
                return new ErrorCommand { Message = IndexErrorMessage };

            return new DoneCommand { TodoList = todoList, TodoFilePath = todoFilePath, Index = index };
        }

        private static ICommand ParseDelete(string inputString, TodoList todoList, string todoFilePath)
        {
            if (!TryParseIndex(inputString, out int index))
                return new ErrorCommand { Message = IndexErrorMessage };

            return new DeleteCommand { TodoList = todoList, TodoFilePath = todoFilePath, Index = index };
        }

        private static ICommand ParseUpdate(string inputString, TodoList todoList, string todoFilePath)
        {
            if (!TryParseIndex(inputString, out int index))
                return new ErrorCommand { Message = IndexErrorMessage };

            string newText = ExtractQuotedText(inputString);
            if (newText == null)
                return new ErrorCommand { Message = UpdateFormatMessage };

            return new UpdateCommand { TodoList = todoList, TodoFilePath = todoFilePath, Index = index, Text = newText };
        }

        private static ICommand ParseRead(string inputString, TodoList todoList)
        {
            if (!TryParseIndex(inputString, out int index))
                return new ErrorCommand { Message = IndexErrorMessage };

            return new ReadCommand { TodoList = todoList, Index = index };
        }

        private static ICommand ParseStatus(string inputString, TodoList todoList, string todoFilePath)
        {
            // формат: status <idx> <статус>
            if (!TryParseIndex(inputString, out int index))
                return new ErrorCommand { Message = IndexErrorMessage };

            string[] parts = inputString.Split(CommandSeparator);
            if (parts.Length < 3 || !Enum.TryParse(parts[2], true, out TodoStatus status) || !Enum.IsDefined(typeof(TodoStatus), status))
                return new ErrorCommand { Message = StatusFormatMessage };

            return new StatusCommand { TodoList = todoList, TodoFilePath = todoFilePath, Index = index, Status = status };
        }

        // Возвращает текст между кавычками или null, если его нет
        private static string ExtractQuotedText(string inputString)
        {
            string[] parts = inputString.Split(QuoteChar);
            if (parts.Length < 2 || parts[1] == "")
                return null;

            return parts[1];
        }

        // Проверяет, есть ли в команде флаг: длинный (--flag) или короткий (-f, в том числе в комбинации -if)
        private static bool HasFlag(string commandText, string longFlag, char shortFlag)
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

        // Берёт индекс из команды (второе слово) и проверяет, что это число
        private static bool TryParseIndex(string inputString, out int index)
        {
            index = -1;
            string[] parts = inputString.Split(CommandSeparator);

            return parts.Length >= 2 && int.TryParse(parts[1], out index);
        }
    }
}
