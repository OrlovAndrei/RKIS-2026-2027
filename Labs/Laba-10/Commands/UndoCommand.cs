public sealed class UndoCommand : ICommand
{
    public void Execute()
    {
        if (AppInfo.UndoStack.Count == 0) { Console.WriteLine("История пуста."); return; }
        ICommand previous = AppInfo.UndoStack.Pop();
        previous.Unexecute();
        AppInfo.RedoStack.Push(previous);
        Console.WriteLine("Команда отменена.");
    }
    public void Unexecute() { }
}
