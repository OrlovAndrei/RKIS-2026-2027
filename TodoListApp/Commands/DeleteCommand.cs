using TodoListApp;

namespace TodoListApp.Commands;

public sealed class DeleteCommand : ICommand
{
    private readonly TodoList _todoList;
    private readonly int _index;

    public DeleteCommand(TodoList todoList, int index)
    {
        ArgumentNullException.ThrowIfNull(todoList);
        _todoList = todoList;
        _index = index;
    }

    public void Execute()
    {
        _todoList.Delete(_index);
        FileManager.SaveTodos(_todoList, FileManager.TodoFilePath);
        Console.WriteLine("Задача удалена.");
    }
}
