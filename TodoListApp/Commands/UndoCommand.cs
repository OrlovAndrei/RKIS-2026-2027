namespace TodoListApp;

public sealed class UndoCommand : ICommand
{
    public void Execute() => CommandHistory.Undo();
}
