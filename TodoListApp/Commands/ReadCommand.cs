namespace TodoListApp;

public sealed class ReadCommand : ICommand
{
    public required TodoList Todos { get; init; }
    public int Index { get; init; }
    public void Execute() => Console.WriteLine(Todos[Index].GetFullInfo());
}
