class StatusCommand : ChangeCommand
{
    private TodoList Todos => AppInfo.Todos;
    public int Index { get; }
    public TodoStatus Status { get; }

    public StatusCommand(int index, TodoStatus status)
    {
        Index = index;
        Status = status;
    }

    protected override void Apply()
    {
        Todos.SetStatus(Index, Status);
    }

}
