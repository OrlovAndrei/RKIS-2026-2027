public class ViewCommand : ICommand
{
    public required TodoList Todos { get; init; }
    public bool ShowIndex { get; init; }
    public bool ShowDone { get; init; }
    public bool ShowDate { get; init; }

    public void Execute() => Todos.View(ShowIndex, ShowDone, ShowDate);
}
