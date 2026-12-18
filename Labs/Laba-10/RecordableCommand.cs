public abstract class RecordableCommand : ICommand
{
    private TodoList? beforeTodos;
    private Profile? beforeProfile;

    public void Execute()
    {
        beforeTodos = AppInfo.Todos.Copy();
        beforeProfile = AppInfo.CurrentProfile.Copy();
        Perform();
        AppInfo.Persist();
    }

    public void Unexecute()
    {
        if (beforeTodos is null || beforeProfile is null) return;
        AppInfo.Todos = beforeTodos;
        AppInfo.CurrentProfile = beforeProfile;
        AppInfo.Persist();
    }

    protected abstract void Perform();
}
