namespace TodoListApp;

internal sealed class DoneCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public int Index { get; init; }

    public void Execute()
    {
        Console.WriteLine(TodoList.Done(Index)
            ? "Задача отмечена выполненной."
            : "Нет задачи с таким индексом.");
    }
}
