internal static class CommandLoop
{
    public static bool Run()
    {
        while (AppInfo.CurrentProfileId is not null)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line is null)
                return true;
            if (string.IsNullOrWhiteSpace(line))
                continue;

            ICommand command = CommandParser.Parse(line);
            try
            {
                command.Execute();
                if (command is EditCommand { HasChanges: true })
                {
                    FileManager.SaveTodos(AppInfo.Todos, AppInfo.TodoFilePath);
                    AppInfo.UndoStack.Push(command);
                    AppInfo.RedoStack.Clear();
                }
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("Индекс задачи вне списка.");
            }
            if (command is ExitCommand { Requested: true })
                return true;
        }

        return false;
    }
}
