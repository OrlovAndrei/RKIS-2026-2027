class ViewCommand : ICommand
{
    private TodoList Todos { get; }
    public bool ShowIndex { get; }
    public bool ShowStatus { get; }
    public bool ShowDate { get; }

    public ViewCommand(TodoList todoList, bool showIndex, bool showStatus, bool showDate)
    {
        Todos = todoList;
        ShowIndex = showIndex;
        ShowStatus = showStatus;
        ShowDate = showDate;
    }

    public void Execute()
    {
        Todos.View(ShowIndex, ShowStatus, ShowDate);
    }

}
