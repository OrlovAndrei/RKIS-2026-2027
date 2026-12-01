namespace TodoListApp.Commands;

public sealed class ViewCommand : ICommand
{
    public TodoList TodoList { get; }

    public bool ShowIndex { get; }

    public bool ShowDone { get; }

    public bool ShowDate { get; }

    public ViewCommand(TodoList todoList, bool showIndex, bool showDone, bool showDate)
    {
        TodoList = todoList;
        ShowIndex = showIndex;
        ShowDone = showDone;
        ShowDate = showDate;
    }

    public void Execute()
    {
        TodoList.View(ShowIndex, ShowDone, ShowDate);
    }
}
