class UndoCommand : ICommand
{
    public void Execute()
    {
        if (!AppInfo.UndoStack.TryPeek(out var command))
        {
            Console.WriteLine("Нет действий для отмены.");
            return;
        }
        command.Unexecute();
        AppInfo.RedoStack.Push(AppInfo.UndoStack.Pop());
    }
}

class RedoCommand : ICommand
{
    public void Execute()
    {
        if (!AppInfo.RedoStack.TryPeek(out var command))
        {
            Console.WriteLine("Нет действий для повтора.");
            return;
        }
        command.Execute();
        AppInfo.UndoStack.Push(AppInfo.RedoStack.Pop());
    }
}
