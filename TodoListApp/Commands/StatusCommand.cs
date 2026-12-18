namespace TodoListApp;

public sealed class StatusCommand : ICommand
{
    private TodoStatus previousStatus;
    private DateTime previousDate;
    private DateTime? updateDate;

    public int Index { get; init; }
    public TodoStatus Status { get; init; }
    public bool ChangesState => true;

    public void Execute()
    {
        TodoList todos = AppInfo.Todos;
        TodoItem item = todos[Index];
        previousStatus = item.Status;
        previousDate = item.LastUpdate;
        updateDate ??= DateTime.Now;
        AppInfo.ApplyTodoChange(
            () => todos.SetStatus(Index, Status, updateDate),
            () => todos.SetStatus(Index, previousStatus, previousDate));
    }

    public void Unexecute()
    {
        TodoList todos = AppInfo.Todos;
        AppInfo.ApplyTodoChange(
            () => todos.SetStatus(Index, previousStatus, previousDate),
            () => todos.SetStatus(Index, Status, updateDate));
    }
}
