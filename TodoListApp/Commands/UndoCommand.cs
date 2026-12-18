class UndoCommand : ICommand
{
    public void Execute()
    {
        if (AppInfo.UndoStack.Count == 0)
        {
            Console.WriteLine("Нет команд для отмены.");
            return;
        }
        ICommand command = AppInfo.UndoStack.Peek();
        command.Unexecute();
        AppInfo.UndoStack.Pop();
        AppInfo.RedoStack.Push(command);
    }

    public void Unexecute() { }
}
