using TodoListApp;

namespace TodoListApp.Commands;

public sealed class UpdateCommand : ICommand
{
    private readonly TodoList _todoList;
    private readonly int _index;
    private readonly string _text;

    public UpdateCommand(TodoList todoList, int index, string text)
    {
        ArgumentNullException.ThrowIfNull(todoList);
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        _todoList = todoList;
        _index = index;
        _text = text;
    }

    public void Execute()
    {
        _todoList.GetItem(_index).UpdateText(_text);
        FileManager.SaveTodos(_todoList, FileManager.TodoFilePath);
        Console.WriteLine("Задача обновлена.");
    }
}
