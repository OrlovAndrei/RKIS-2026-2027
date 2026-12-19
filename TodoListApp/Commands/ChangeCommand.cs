abstract class ChangeCommand : ICommand
{
    private TodoList? beforeTodos;
    private TodoList? afterTodos;

    public void Execute()
    {
        if (afterTodos != null)
            AppInfo.Todos.CopyFrom(afterTodos);
        else
        {
            beforeTodos = AppInfo.Todos.Copy();
            Apply();
            afterTodos = AppInfo.Todos.Copy();
        }
        AppInfo.Save();
    }

    protected abstract void Apply();

    public void Unexecute()
    {
        if (beforeTodos == null) return;
        AppInfo.Todos.CopyFrom(beforeTodos);
        AppInfo.Save();
    }
}
