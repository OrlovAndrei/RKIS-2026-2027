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
        todos.SetStatus(Index, Status, updateDate);
    }

    public void Unexecute() => AppInfo.Todos.SetStatus(Index, previousStatus, previousDate);
}
