public class DeleteCommand : ICommand
{
    public required TodoList Todos { get; init; }
    public int Index { get; init; }
    public void Execute() => Todos.Delete(Index);
}
