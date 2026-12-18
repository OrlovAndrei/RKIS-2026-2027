public sealed class RedoCommand : ICommand
{
    public void Execute()
    {
        if (AppInfo.RedoStack.Count == 0) { Console.WriteLine("Повторять нечего."); return; }
        ICommand previous = AppInfo.RedoStack.Pop();
        previous.Execute();
        AppInfo.UndoStack.Push(previous);
        Console.WriteLine("Команда повторена.");
    }
    public void Unexecute() { }
}
