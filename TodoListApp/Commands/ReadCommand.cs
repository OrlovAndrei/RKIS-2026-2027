namespace TodoListApp;

public sealed class ReadCommand : ICommand
{
    public int Index { get; init; }
    public void Execute() => Console.WriteLine(AppInfo.Todos[Index].GetFullInfo());
}
