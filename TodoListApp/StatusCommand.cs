namespace TodoListApp;

internal sealed class StatusCommand : ICommand
{
    public required TodoList TodoList { get; init; }
    public int Index { get; init; }
    public TodoStatus Status { get; init; }

    public void Execute()
    {
        if (TodoList.SetStatus(Index, Status))
        {
            TodoList.Save();
            Console.WriteLine("Статус изменён.");
        }
        else
        {
            Console.WriteLine("Нет задачи с таким индексом.");
        }
    }
}
