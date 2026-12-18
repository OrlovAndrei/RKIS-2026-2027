namespace TodoListApp;

public sealed class RedoCommand : ICommand
{
    public void Execute() => CommandHistory.Redo();
}
