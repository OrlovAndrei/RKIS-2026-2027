namespace TodoListApp;

public static class CommandHistory
{
    public static void Execute(ICommand command)
    {
        command.Execute();
        if (command.ChangesState)
        {
            AppInfo.UndoStack.Push(command);
            AppInfo.RedoStack.Clear();
        }
    }

    public static void Undo()
    {
        if (!AppInfo.UndoStack.TryPeek(out ICommand? command))
        {
            Console.WriteLine("Нечего отменять.");
            return;
        }

        command.Unexecute();
        AppInfo.UndoStack.Pop();
        AppInfo.RedoStack.Push(command);
    }

    public static void Redo()
    {
        if (!AppInfo.RedoStack.TryPeek(out ICommand? command))
        {
            Console.WriteLine("Нечего повторять.");
            return;
        }

        command.Execute();
        AppInfo.RedoStack.Pop();
        AppInfo.UndoStack.Push(command);
    }
}
