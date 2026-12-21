using TodoListApp;

namespace TodoListApp.Commands;

public sealed class StatusCommand : ICommand
{
    private readonly TodoList _todoList;
    private readonly int _index;
    private readonly TodoStatus _status;

    public StatusCommand(TodoList todoList, int index, TodoStatus status)
    {
        ArgumentNullException.ThrowIfNull(todoList);
        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status));

        _todoList = todoList;
        _index = index;
        _status = status;
    }

    public void Execute()
    {
        _todoList.SetStatus(_index, _status);
        FileManager.SaveTodos(_todoList, FileManager.TodoFilePath);
        Console.WriteLine($"Статус задачи изменён на {_status}.");
    }
}
