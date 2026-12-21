using TodoListApp;

namespace TodoListApp.Commands;

public sealed class ViewCommand : ICommand
{
    private readonly TodoList _todoList;

    public ViewCommand(TodoList todoList, bool showIndex, bool showStatus, bool showDate)
    {
        ArgumentNullException.ThrowIfNull(todoList);
        _todoList = todoList;
        ShowIndex = showIndex;
        ShowStatus = showStatus;
        ShowDate = showDate;
    }

    public bool ShowIndex { get; }

    public bool ShowStatus { get; }

    public bool ShowDate { get; }

    public void Execute() => _todoList.View(ShowIndex, ShowStatus, ShowDate);
}
