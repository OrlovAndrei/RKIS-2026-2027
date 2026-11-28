namespace TodoListApp;

internal sealed class ViewCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public bool ShowIndex { get; init; }
    public bool ShowStatus { get; init; }
    public bool ShowDate { get; init; }

    public void Execute() => TodoList.View(ShowIndex, ShowStatus, ShowDate);
}
