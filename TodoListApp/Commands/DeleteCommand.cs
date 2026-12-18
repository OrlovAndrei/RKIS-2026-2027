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
        AppInfo.ApplyTodoChange(() => todos.Delete(Index), () => todos.Insert(Index, item));
        deletedItem = item;
    }

    public void Unexecute()
    {
        TodoList todos = AppInfo.Todos;
        TodoItem item = deletedItem ?? throw new InvalidOperationException();
        AppInfo.ApplyTodoChange(() => todos.Insert(Index, item), () => todos.Delete(Index));
    }
}
