namespace TodoListApp;

internal sealed class DeleteCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public int Index { get; init; }

    public void Execute()
    {
        Console.WriteLine(TodoList.Delete(Index) ? "Задача удалена." : "Нет задачи с таким индексом.");
    }
}
