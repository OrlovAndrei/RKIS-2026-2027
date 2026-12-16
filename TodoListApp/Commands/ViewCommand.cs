namespace TodoListApp.Commands;

public sealed class ViewCommand : ICommand
{
    public TodoList TodoList { get; }

    public bool ShowIndex { get; }

    public bool ShowStatus { get; }

    public bool ShowDate { get; }

    public ViewCommand(TodoList todoList, bool showIndex, bool showStatus, bool showDate)
    {
        TodoList = todoList;
        ShowIndex = showIndex;
        ShowStatus = showStatus;
        ShowDate = showDate;
    }

    public void Execute()
    {
        TodoList.View(ShowIndex, ShowStatus, ShowDate);
    }
}
