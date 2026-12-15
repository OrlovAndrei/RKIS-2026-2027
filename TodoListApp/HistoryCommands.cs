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
