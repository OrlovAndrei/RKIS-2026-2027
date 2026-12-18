namespace TodoListApp;

public sealed class ViewCommand : ICommand
{
    public bool ShowIndex { get; init; }
    public bool ShowStatus { get; init; }
    public bool ShowDate { get; init; }
    public void Execute() => AppInfo.Todos.View(ShowIndex, ShowStatus, ShowDate);
}
