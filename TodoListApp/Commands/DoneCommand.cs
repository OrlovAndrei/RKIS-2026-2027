using TodoListApp;

namespace TodoListApp.Commands;

public sealed class DoneCommand : ICommand
{
    private readonly TodoList _todoList;
    private readonly int _index;

    public DoneCommand(TodoList todoList, int index)
    {
        ArgumentNullException.ThrowIfNull(todoList);
        _todoList = todoList;
        _index = index;
    }

    public void Execute()
    {
        _todoList.GetItem(_index).MarkDone();
        FileManager.SaveTodos(_todoList, FileManager.TodoFilePath);
        Console.WriteLine("Задача отмечена выполненной.");
    }
}
