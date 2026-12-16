public class StatusCommand : ICommand
{
    public required TodoList Todos { get; init; }
    public int Index { get; init; }
    public TodoStatus Status { get; init; }
    public void Execute() => Todos.SetStatus(Index, Status);
}
