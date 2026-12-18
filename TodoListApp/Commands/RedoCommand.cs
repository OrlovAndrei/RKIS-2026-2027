class RedoCommand : ICommand
{
    public void Execute()
    {
        if (AppInfo.RedoStack.Count == 0)
        {
            Console.WriteLine("Нет команд для повтора.");
            return;
        }
        ICommand command = AppInfo.RedoStack.Peek();
        command.Execute();
        AppInfo.RedoStack.Pop();
        AppInfo.UndoStack.Push(command);
    }

    public void Unexecute() { }
}
