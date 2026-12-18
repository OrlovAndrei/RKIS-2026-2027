namespace TodoListApp;

public sealed class ViewCommand : ICommand
{
    public required TodoList Todos { get; init; }
    public bool ShowIndex { get; init; }
    public bool ShowStatus { get; init; }
    public bool ShowDate { get; init; }
    public void Execute() => Todos.View(ShowIndex, ShowStatus, ShowDate);
}
