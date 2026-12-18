namespace TodoList;
internal interface ICommand
{
    void Execute();
    void Unexecute() { }
    bool Changed => false;
}
internal abstract class ChangeCommand : ICommand
{
    private List<TodoItem>? _before;
    private List<TodoItem>? _after;
    public bool Changed { get; private set; }
    public void Execute()
    {
        if (_after is not null) { AppInfo.Todos.Restore(_after); Changed = true; return; }
        _before = AppInfo.Todos.Snapshot(); Changed = Apply();
        if (Changed) _after = AppInfo.Todos.Snapshot();
    }
    protected abstract bool Apply();
    public void Unexecute() { if (_before is not null && Changed) AppInfo.Todos.Restore(_before); }
}
