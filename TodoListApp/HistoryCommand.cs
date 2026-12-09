internal sealed class HistoryCommand(bool redo) : ICommand
{
    public void Execute()
    {
        Stack<ICommand> source = redo ? AppInfo.RedoStack : AppInfo.UndoStack;
        Stack<ICommand> target = redo ? AppInfo.UndoStack : AppInfo.RedoStack;
        if (!source.TryPeek(out ICommand? command))
        {
            Console.WriteLine(redo ? "Нечего повторять." : "Нечего отменять.");
            return;
        }

        if (redo)
            command.Execute();
        else
            command.Unexecute();

        FileManager.SaveTodos(AppInfo.Todos, AppInfo.TodoFilePath);
        source.Pop();
        target.Push(command);
    }
}
