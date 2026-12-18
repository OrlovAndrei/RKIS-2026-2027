abstract class ChangeCommand : ICommand
{
    private TodoList? beforeTodos;
    private TodoList? afterTodos;
    private Profile? beforeProfile;
    private Profile? afterProfile;

    public void Execute()
    {
        if (afterTodos != null && afterProfile != null)
        {
            AppInfo.Todos.CopyFrom(afterTodos);
            AppInfo.CurrentProfile.CopyFrom(afterProfile);
        }
        else
        {
            beforeTodos = AppInfo.Todos.Copy();
            beforeProfile = AppInfo.CurrentProfile.Copy();
            Apply();
            afterTodos = AppInfo.Todos.Copy();
            afterProfile = AppInfo.CurrentProfile.Copy();
        }
        AppInfo.Save();
    }

    protected abstract void Apply();

    public void Unexecute()
    {
        if (beforeTodos == null || beforeProfile == null) return;
        AppInfo.Todos.CopyFrom(beforeTodos);
        AppInfo.CurrentProfile.CopyFrom(beforeProfile);
        AppInfo.Save();
    }
}
