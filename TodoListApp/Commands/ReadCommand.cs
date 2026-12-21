using TodoListApp;

namespace TodoListApp.Commands;

public sealed class ReadCommand : ICommand
{
    private readonly TodoList _todoList;
    private readonly int _index;

    public ReadCommand(TodoList todoList, int index)
    {
        ArgumentNullException.ThrowIfNull(todoList);
        _todoList = todoList;
        _index = index;
    }

    public void Execute() => Console.WriteLine(_todoList.GetItem(_index).GetFullInfo());
}
