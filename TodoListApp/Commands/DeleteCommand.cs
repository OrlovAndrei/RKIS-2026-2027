namespace TodoListApp;

public sealed class DeleteCommand : ICommand
{
    private TodoItem? deletedItem;

    public int Index { get; init; }
    public bool ChangesState => true;

    public void Execute()
    {
        TodoList todos = AppInfo.Todos;
        TodoItem item = todos[Index];
        todos.Delete(Index);
        deletedItem = item;
    }

    public void Unexecute() =>
        AppInfo.Todos.Insert(Index, deletedItem ?? throw new InvalidOperationException());
}
