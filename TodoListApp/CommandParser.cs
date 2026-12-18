internal static class CommandParser
{
    public static ICommand Parse(string inputString, TodoList todoList, Profile profile)
    {
        var (command, arguments) = CommandArguments.SplitCommand(inputString);
        return command switch
        {
            "help" => new HelpCommand(),
            "profile" => new ProfileCommand { Profile = profile },
            "add" => ParseAdd(arguments, todoList),
            "view" => ParseView(arguments, todoList),
            "read" => CommandArguments.TryReadIndex(arguments, out int readIndex)
                ? new ReadCommand { TodoList = todoList, Index = readIndex }
                : new ErrorCommand { Message = "Формат: read <idx>" },
            "done" => CommandArguments.TryReadIndex(arguments, out int doneIndex)
                ? new DoneCommand { TodoList = todoList, Index = doneIndex }
                : new ErrorCommand { Message = "Формат: done <idx>" },
            "delete" => CommandArguments.TryReadIndex(arguments, out int deleteIndex)
                ? new DeleteCommand { TodoList = todoList, Index = deleteIndex }
                : new ErrorCommand { Message = "Формат: delete <idx>" },
            "update" => CommandArguments.TryReadUpdate(arguments, out int updateIndex, out string text)
                ? new UpdateCommand { TodoList = todoList, Index = updateIndex, Text = text }
                : new ErrorCommand { Message = "Формат: update <idx> \"новый текст\"" },
            "exit" => new ExitCommand(),
            _ => new ErrorCommand { Message = "Неизвестная команда. Введите help." }
        };
    }

    private static ICommand ParseAdd(string arguments, TodoList todoList)
    {
        if (CommandArguments.IsMultiline(arguments))
        {
            return new AddCommand { TodoList = todoList, Multiline = true };
        }

        return CommandArguments.TryReadText(arguments, out string text)
            ? new AddCommand { TodoList = todoList, Text = text }
            : new ErrorCommand { Message = "Формат: add \"текст задачи\" или add --multiline" };
    }

    private static ICommand ParseView(string arguments, TodoList todoList)
    {
        if (!CommandArguments.TryReadViewFlags(arguments, out bool showIndex, out bool showDone, out bool showDate))
        {
            return new ErrorCommand { Message = "Неизвестный флаг команды view. Введите help." };
        }

        return new ViewCommand
        {
            TodoList = todoList,
            ShowIndex = showIndex,
            ShowDone = showDone,
            ShowDate = showDate
        };
    }
}
