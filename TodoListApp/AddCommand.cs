public class AddCommand : ICommand
{
    public required TodoList Todos { get; init; }
    public required string Text { get; init; }
    public bool IsMultiline { get; init; }

    public void Execute() => Todos.Add(new TodoItem(Text));
}
