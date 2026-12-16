public class UpdateCommand : ICommand
{
    public required TodoList Todos { get; init; }
    public int Index { get; init; }
    public required string Text { get; init; }
    public void Execute() => Todos.Update(Index, Text);
}
