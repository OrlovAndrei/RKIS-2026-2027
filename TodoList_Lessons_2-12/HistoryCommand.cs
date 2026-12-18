namespace TodoList;
internal sealed class HistoryCommand : ICommand
{
    public bool Redo { get; init; }
    public void Execute()
    {
        var source = Redo ? AppInfo.RedoStack : AppInfo.UndoStack;
        var destination = Redo ? AppInfo.UndoStack : AppInfo.RedoStack;
        if (source.Count == 0) { Console.WriteLine("История пуста."); return; }
        var command = source.Peek();
        if (Redo) command.Execute(); else command.Unexecute();
        source.Pop(); destination.Push(command);
        Console.WriteLine(Redo ? "Действие повторено." : "Действие отменено.");
    }
}
