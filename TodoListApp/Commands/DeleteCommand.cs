namespace TodoListApp;

public sealed class DeleteCommand : ICommand
{
    public required TodoList Todos { get; init; }
    public required string FilePath { get; init; }
    public int Index { get; init; }

    public void Execute()
    {
        Todos.Delete(Index);
        FileManager.SaveTodos(Todos, FilePath);
    }
}
