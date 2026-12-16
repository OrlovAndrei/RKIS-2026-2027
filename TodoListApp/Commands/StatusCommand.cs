namespace TodoListApp.Commands;

public sealed class StatusCommand : ICommand
{
    public TodoList TodoList { get; }

    public int Index { get; }

    public TodoStatus Status { get; }

    public StatusCommand(TodoList todoList, int index, TodoStatus status)
    {
        TodoList = todoList;
        Index = index;
        Status = status;
    }

    public void Execute()
    {
        if (Index < 0 || Index >= TodoList.Count)
        {
            Console.WriteLine("Задачи с таким индексом не существует.");
            return;
        }

        TodoList.SetStatus(Index, Status);
        FileManager.SaveTodos(TodoList, FileManager.TodoFilePath);
        Console.WriteLine($"Статус задачи {Index} изменён на {Status}.");
    }
}
