namespace TodoListApp;

internal sealed class ReadCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public int Index { get; init; }

    public void Execute()
    {
        TodoItem? item = TodoList.GetItem(Index);
        Console.WriteLine(item?.GetFullInfo() ?? "Нет задачи с таким индексом.");
    }
}
